using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

namespace ImageClassifier.Services
{
    /// <summary>
    /// ML.NET Vision (Transfer Learning - MobileNetV2 / ResNetV250) kullanarak
    /// görüntü sınıflandırma modelini eğiten, diske kaydeden/yükleyen ve tekil/toplu tahmin yapan servis.
    /// </summary>
    public class ImageClassifierService : IDisposable
    {
        private readonly MLContext _mlContext;
        private ITransformer? _trainedModel;
        private DataViewSchema? _modelSchema;
        private PredictionEngine<InMemoryImageData, ImagePrediction>? _predictionEngine;
        private string[] _classLabels = Array.Empty<string>();
        private readonly object _predictLock = new();

        public event Action<string>? OnLog;
        public event Action<string>? OnError;

        public bool IsModelLoaded => _trainedModel != null && _predictionEngine != null;
        public string[] ClassLabels => _classLabels;
        public string CurrentModelPath { get; private set; } = string.Empty;

        public ImageClassifierService(int seed = 42)
        {
            _mlContext = new MLContext(seed);
            _mlContext.Log += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(e.Message) && !e.Message.Contains("Channel"))
                {
                    OnLog?.Invoke($"[ML] {e.Message.Trim()}");
                }
            };
        }

        /// <summary>
        /// Verilen etiketli görüntü klasörü üzerinden Transfer Learning ile sınıflandırma modelini eğitir.
        /// </summary>
        public TrainingMetrics TrainModel(
            string datasetRootPath,
            string outputModelPath,
            ImageClassificationTrainer.Architecture architecture = ImageClassificationTrainer.Architecture.MobilenetV2,
            int epochs = 40,
            int batchSize = 10,
            double validationFraction = 0.2)
        {
            var stopwatch = Stopwatch.StartNew();

            var (imageInfos, summary) = DatasetLoader.LoadFromDirectory(datasetRootPath);
            if (summary.CategoryCounts.Count < 2)
            {
                throw new InvalidOperationException("Model eğitimi için en az 2 farklı kategori gereklidir.");
            }
            if (imageInfos.Count < 4)
            {
                throw new InvalidOperationException("Model eğitimi için yeterli sayıda görüntü bulunamadı (en az 4 adet).");
            }

            OnLog?.Invoke($"Veri seti tarandı: {summary.CategoryCounts.Count} kategori, toplam {imageInfos.Count} görüntü.");

            // Görüntüleri bellek içi bayt dizisine dönüştür
            var inMemoryData = new List<InMemoryImageData>(imageInfos.Count);
            foreach (var item in imageInfos)
            {
                if (IsValidImageContent(item.ImagePath))
                {
                    inMemoryData.Add(new InMemoryImageData
                    {
                        Image = File.ReadAllBytes(item.ImagePath),
                        Label = item.Label,
                        ImagePath = item.ImagePath
                    });
                }
            }

            // Karıştır (Shuffle) ve Eğitim / Doğrulama olarak böl
            IDataView fullData = _mlContext.Data.LoadFromEnumerable(inMemoryData);
            fullData = _mlContext.Data.ShuffleRows(fullData, seed: 42);

            var split = _mlContext.Data.TrainTestSplit(fullData, testFraction: validationFraction);
            IDataView trainSet = split.TrainSet;
            IDataView validationSet = split.TestSet;

            // Pipeline'ı kur: Önce Label sütununu anahtar değere çevir, ardından ImageClassificationTrainer uygula
            var preProcessingPipeline = _mlContext.Transforms.Conversion.MapValueToKey(
                outputColumnName: "LabelAsKey",
                inputColumnName: nameof(InMemoryImageData.Label),
                keyOrdinality: Microsoft.ML.Transforms.ValueToKeyMappingEstimator.KeyOrdinality.ByValue);

            var preProcessedTransformer = preProcessingPipeline.Fit(fullData);
            var preProcessedValidation = preProcessedTransformer.Transform(validationSet);

            string workspaceDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "YMH219_MLNET_Cache");
            Directory.CreateDirectory(workspaceDir);

            EnsurePretrainedWeights(architecture);

            var classifierOptions = new ImageClassificationTrainer.Options
            {
                FeatureColumnName = nameof(InMemoryImageData.Image),
                LabelColumnName = "LabelAsKey",
                ValidationSet = preProcessedValidation,
                Arch = architecture,
                Epoch = epochs,
                BatchSize = batchSize,
                LearningRate = 0.01f,
                WorkspacePath = workspaceDir,
                ReuseTrainSetBottleneckCachedValues = true,
                ReuseValidationSetBottleneckCachedValues = true,
                MetricsCallback = metrics =>
                {
                    if (metrics?.Train != null)
                    {
                        OnLog?.Invoke($"[Eğitim] Epoch {metrics.Train.Epoch}: Doğruluk = {metrics.Train.Accuracy:P1}, Kayıp = {metrics.Train.CrossEntropy:F4}");
                    }
                    else if (metrics?.Bottleneck != null)
                    {
                        OnLog?.Invoke($"[Özellik Çıkarımı] {metrics.Bottleneck.DatasetUsed} ({metrics.Bottleneck.Index}) işleniyor...");
                    }
                }
            };

            OnLog?.Invoke($"Transfer Learning başlatılıyor ({architecture}, Epoch: {epochs})...");

            var trainingPipeline = preProcessingPipeline
                .Append(_mlContext.MulticlassClassification.Trainers.ImageClassification(classifierOptions))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue(
                    outputColumnName: "PredictedLabel",
                    inputColumnName: "PredictedLabel"));

            ITransformer model = trainingPipeline.Fit(trainSet);

            // Doğrulama seti üzerinde metrikleri hesapla
            IDataView predictions = model.Transform(validationSet);
            var evalMetrics = _mlContext.MulticlassClassification.Evaluate(predictions, labelColumnName: "LabelAsKey");

            // Modeli diske kaydet
            string? modelDir = Path.GetDirectoryName(outputModelPath);
            if (!string.IsNullOrWhiteSpace(modelDir))
            {
                Directory.CreateDirectory(modelDir);
            }

            _mlContext.Model.Save(model, fullData.Schema, outputModelPath);
            stopwatch.Stop();

            // Aktif modeli belleğe yükle
            SetActiveModel(model, fullData.Schema, outputModelPath);

            int trainCount = (int)Math.Round(inMemoryData.Count * (1.0 - validationFraction));
            int valCount = Math.Max(1, inMemoryData.Count - trainCount);

            var resultMetrics = new TrainingMetrics
            {
                MicroAccuracy = evalMetrics.MicroAccuracy,
                MacroAccuracy = evalMetrics.MacroAccuracy,
                LogLoss = evalMetrics.LogLoss,
                TotalTrainingImages = trainCount,
                TotalValidationImages = valCount,
                CategoryCount = summary.CategoryCounts.Count,
                DurationSeconds = stopwatch.Elapsed.TotalSeconds,
                DeviceInfo = $"CPU ({architecture} Transfer Learning)",
                ModelFilePath = outputModelPath
            };

            OnLog?.Invoke($"Eğitim tamamlandı! Doğruluk: {resultMetrics.MicroAccuracy:P2} | Süre: {resultMetrics.DurationSeconds:F1} sn");
            return resultMetrics;
        }

        /// <summary>
        /// Daha önce eğitilmiş .zip uzantılı ML.NET modelini diskten yükler.
        /// </summary>
        public bool LoadModel(string modelPath)
        {
            if (string.IsNullOrWhiteSpace(modelPath) || !File.Exists(modelPath))
            {
                OnError?.Invoke($"Model dosyası bulunamadı: {modelPath}");
                return false;
            }

            try
            {
                ITransformer loadedModel = _mlContext.Model.Load(modelPath, out DataViewSchema schema);
                SetActiveModel(loadedModel, schema, modelPath);
                OnLog?.Invoke($"Model başarıyla yüklendi: {Path.GetFileName(modelPath)} ({_classLabels.Length} kategori)");
                return true;
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Model dosyası yüklenirken hata oluştu (bozuk veya uyumsuz dosya): {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Tek bir görüntü dosyasını sınıflandırır ve tüm kategorilerin güven skorlarını döner.
        /// </summary>
        public ClassificationResult PredictSingle(string imagePath)
        {
            if (!IsModelLoaded || _predictionEngine == null)
            {
                throw new InvalidOperationException("Tahmin yapabilmek için önce bir model yüklemeli veya eğitmelisiniz.");
            }

            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
            {
                throw new FileNotFoundException("Seçilen görüntü dosyası bulunamadı.", imagePath);
            }

            if (!DatasetLoader.IsSupportedImageFile(imagePath) || !IsValidImageContent(imagePath))
            {
                throw new InvalidDataException($"Geçersiz veya bozuk görüntü dosyası: {Path.GetFileName(imagePath)}");
            }

            var sw = Stopwatch.StartNew();
            byte[] imageBytes = File.ReadAllBytes(imagePath);

            var input = new InMemoryImageData
            {
                Image = imageBytes,
                ImagePath = imagePath,
                Label = string.Empty
            };

            ImagePrediction prediction;
            lock (_predictLock)
            {
                prediction = _predictionEngine.Predict(input);
            }
            sw.Stop();

            var allScores = BuildScoreList(prediction.Score);
            float topConfidence = allScores.Count > 0 ? allScores[0].Confidence : 0f;
            string predictedLabel = !string.IsNullOrWhiteSpace(prediction.PredictedLabel)
                ? prediction.PredictedLabel
                : (allScores.Count > 0 ? allScores[0].Label : "Bilinmiyor");

            return new ClassificationResult
            {
                ImagePath = imagePath,
                FileName = Path.GetFileName(imagePath),
                PredictedLabel = predictedLabel,
                TopConfidence = topConfidence,
                AllScores = allScores,
                InferenceTimeMs = sw.ElapsedMilliseconds,
                Timestamp = DateTime.Now
            };
        }

        /// <summary>
        /// Belirtilen klasördeki tüm desteklenen görüntüleri toplu olarak sınıflandırır.
        /// </summary>
        public List<ClassificationResult> PredictBatch(
            string folderPath,
            bool includeSubdirectories = false,
            Action<int, int, ClassificationResult>? onItemProcessed = null,
            System.Threading.CancellationToken cancellationToken = default)
        {
            if (!IsModelLoaded)
            {
                throw new InvalidOperationException("Toplu tahmin için yüklü bir model gereklidir.");
            }

            if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"Klasör bulunamadı: {folderPath}");
            }

            var searchOption = includeSubdirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            var imageFiles = Directory.GetFiles(folderPath, "*.*", searchOption)
                                      .Where(f => DatasetLoader.IsSupportedImageFile(f))
                                      .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                                      .ToList();

            var results = new List<ClassificationResult>(imageFiles.Count);
            for (int i = 0; i < imageFiles.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    var res = PredictSingle(imageFiles[i]);
                    results.Add(res);
                    onItemProcessed?.Invoke(i + 1, imageFiles.Count, res);
                }
                catch (Exception ex)
                {
                    OnError?.Invoke($"{Path.GetFileName(imageFiles[i])} atlandı: {ex.Message}");
                }
            }

            return results;
        }

        /// <summary>
        /// Proje kök dizininde önceden eğitilmiş model dosyasını arar.
        /// </summary>
        public static string ResolveDefaultModelPath()
        {
            var current = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            for (int i = 0; i < 6 && current != null; i++)
            {
                string modelsDir = Path.Combine(current.FullName, "Models");
                string candidate = Path.Combine(modelsDir, "image_classifier_model.zip");
                if (File.Exists(candidate))
                {
                    return candidate;
                }
                if (Directory.Exists(Path.Combine(current.FullName, "Dataset")))
                {
                    return candidate;
                }
                current = current.Parent;
            }
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models", "image_classifier_model.zip");
        }

        private void SetActiveModel(ITransformer model, DataViewSchema schema, string modelPath)
        {
            lock (_predictLock)
            {
                _predictionEngine?.Dispose();
                _trainedModel = model;
                _modelSchema = schema;
                CurrentModelPath = modelPath;
                _predictionEngine = _mlContext.Model.CreatePredictionEngine<InMemoryImageData, ImagePrediction>(model);
                _classLabels = ExtractClassLabels(_predictionEngine.OutputSchema);
            }
        }

        private static string[] ExtractClassLabels(DataViewSchema outputSchema)
        {
            // 1. Score sütununun SlotNames bilgisini okumayı dene
            if (outputSchema.GetColumnOrNull("Score") is DataViewSchema.Column scoreCol && scoreCol.HasSlotNames())
            {
                var slotNames = default(VBuffer<ReadOnlyMemory<char>>);
                scoreCol.GetSlotNames(ref slotNames);
                return slotNames.DenseValues().Select(v => v.ToString()).ToArray();
            }

            // 2. Alternatif olarak LabelAsKey sütununun KeyValues bilgisini oku
            if (outputSchema.GetColumnOrNull("LabelAsKey") is DataViewSchema.Column keyCol)
            {
                var keyValues = default(VBuffer<ReadOnlyMemory<char>>);
                keyCol.GetKeyValues(ref keyValues);
                return keyValues.DenseValues().Select(v => v.ToString()).ToArray();
            }

            return Array.Empty<string>();
        }

        private List<ClassConfidence> BuildScoreList(float[] scores)
        {
            var list = new List<ClassConfidence>();
            if (scores == null || scores.Length == 0) return list;

            for (int i = 0; i < scores.Length; i++)
            {
                string label = i < _classLabels.Length ? _classLabels[i] : $"Sınıf {i + 1}";
                list.Add(new ClassConfidence
                {
                    Label = label,
                    Confidence = scores[i]
                });
            }

            return list.OrderByDescending(c => c.Confidence).ToList();
        }

        private void EnsurePretrainedWeights(ImageClassificationTrainer.Architecture architecture)
        {
            if (architecture != ImageClassificationTrainer.Architecture.MobilenetV2) return;

            try
            {
                string mlnetTempDir = Path.Combine(Path.GetTempPath(), "MLNET");
                Directory.CreateDirectory(mlnetTempDir);
                string metaPath = Path.Combine(mlnetTempDir, "mobilenet_v2.meta");

                // 24.5 MB boyutunda tam inmişse tekrar indirme
                if (File.Exists(metaPath) && new FileInfo(metaPath).Length > 20_000_000)
                {
                    return;
                }

                OnLog?.Invoke("Önceden eğitilmiş MobileNetV2 temel ağırlıkları indiriliyor (~24 MB)...");
                System.Threading.Tasks.Task.Run(async () =>
                {
                    using var http = new HttpClient { Timeout = TimeSpan.FromMinutes(3) };
                    using var resp = await http.GetAsync(
                        "https://aka.ms/mlnet-resources/meta/mobilenet_v2.meta",
                        HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
                    resp.EnsureSuccessStatusCode();

                    string tempDownload = metaPath + ".tmp";
                    using (var netStream = await resp.Content.ReadAsStreamAsync().ConfigureAwait(false))
                    using (var fs = new FileStream(tempDownload, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        await netStream.CopyToAsync(fs).ConfigureAwait(false);
                    }

                    File.Move(tempDownload, metaPath, overwrite: true);
                }).GetAwaiter().GetResult();
                OnLog?.Invoke("MobileNetV2 temel ağırlıkları başarıyla önbelleğe alındı.");
            }
            catch (Exception ex)
            {
                OnLog?.Invoke($"Uyarı: Temel ağırlık ön-indirmesi atlandı ({ex.Message}), ML.NET tarafından denenecek.");
            }
        }

        private static bool IsValidImageContent(string filePath)
        {
            try
            {
                using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                using var img = Image.FromStream(fs, useEmbeddedColorManagement: false, validateImageData: false);
                return img.Width > 0 && img.Height > 0;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            lock (_predictLock)
            {
                _predictionEngine?.Dispose();
                _predictionEngine = null;
            }
        }
    }
}
