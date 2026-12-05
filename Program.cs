using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ImageClassifier.Services;

namespace ImageClassifier
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana giriş noktası.
        /// --train-test parametresi ile ML.NET model eğitimi ve doğrulaması,
        /// --verify-services parametresi ile kayıtlı model yükleme, toplu tahmin ve rapor dışa aktarma testleri çalıştırılabilir.
        /// </summary>
        [STAThread]
        static int Main(string[] args)
        {
            ApplicationConfiguration.Initialize();

            if (args != null && args.Any(a => a.Equals("--train-test", StringComparison.OrdinalIgnoreCase)))
            {
                return RunCliTrainAndTest();
            }

            if (args != null && args.Any(a => a.Equals("--verify-services", StringComparison.OrdinalIgnoreCase)))
            {
                return RunCliVerifyServices();
            }

            using var placeholderForm = new Form
            {
                Text = "YMH 219 - ML.NET Görüntü Sınıflandırma (Motor Hazır - UI 3. Gün) | İsmail Özdemir (250541109)",
                Width = 860,
                Height = 500,
                StartPosition = FormStartPosition.CenterScreen
            };

            Application.Run(placeholderForm);
            return 0;
        }

        private static int RunCliTrainAndTest()
        {
            try
            {
                string? datasetPath = DatasetLoader.ResolveDefaultDatasetPath();
                if (datasetPath == null)
                {
                    Console.Error.WriteLine("[ERROR] Dataset klasörü bulunamadı.");
                    return 1;
                }

                string modelPath = ImageClassifierService.ResolveDefaultModelPath();
                using var service = new ImageClassifierService();
                service.OnLog += msg => Console.WriteLine(msg);
                service.OnError += msg => Console.Error.WriteLine("[HATA] " + msg);

                var metrics = service.TrainModel(datasetPath, modelPath, epochs: 30);
                Console.WriteLine($"[METRICS] MicroAccuracy={metrics.MicroAccuracy:P2}, MacroAccuracy={metrics.MacroAccuracy:P2}, Duration={metrics.DurationSeconds:F1}s");
                Console.WriteLine($"[CLASSES] {string.Join(", ", service.ClassLabels)}");

                foreach (var dir in Directory.GetDirectories(datasetPath))
                {
                    var sample = Directory.GetFiles(dir, "*.jpg").FirstOrDefault();
                    if (sample != null)
                    {
                        var pred = service.PredictSingle(sample);
                        Console.WriteLine($"[PREDICT] Gerçek={Path.GetFileName(dir)} | Tahmin={pred.PredictedLabel} ({pred.TopConfidence:P1}) | {pred.InferenceTimeMs}ms");
                    }
                }

                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[EXCEPTION] {ex}");
                return 1;
            }
        }

        private static int RunCliVerifyServices()
        {
            try
            {
                string modelPath = ImageClassifierService.ResolveDefaultModelPath();
                string? datasetPath = DatasetLoader.ResolveDefaultDatasetPath();
                if (datasetPath == null || !File.Exists(modelPath))
                {
                    Console.Error.WriteLine("[ERROR] Model veya Dataset bulunamadı.");
                    return 1;
                }

                using var service = new ImageClassifierService();
                service.OnLog += msg => Console.WriteLine(msg);
                service.OnError += msg => Console.Error.WriteLine("[HATA] " + msg);

                if (!service.LoadModel(modelPath))
                {
                    return 1;
                }

                string sampleFolder = Path.Combine(datasetPath, "Papatya");
                var batchResults = service.PredictBatch(sampleFolder);
                Console.WriteLine($"[BATCH] {batchResults.Count} adet görüntü toplu tahmin edildi.");

                int correct = batchResults.Count(r => r.PredictedLabel.Equals("Papatya", StringComparison.OrdinalIgnoreCase));
                Console.WriteLine($"[BATCH-ACCURACY] Papatya klasörü doğruluk: {correct}/{batchResults.Count}");

                string tempDir = Path.Combine(Path.GetTempPath(), "ymh219_verify_" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(tempDir);
                try
                {
                    string csvPath = Path.Combine(tempDir, "rapor.csv");
                    string jsonPath = Path.Combine(tempDir, "rapor.json");
                    string txtPath = Path.Combine(tempDir, "rapor.txt");

                    ReportExportService.ExportToCsv(batchResults, csvPath);
                    ReportExportService.ExportToJson(batchResults, jsonPath);
                    ReportExportService.ExportToTxt(batchResults, txtPath);

                    Console.WriteLine($"[EXPORT] CSV={new FileInfo(csvPath).Length}B, JSON={new FileInfo(jsonPath).Length}B, TXT={new FileInfo(txtPath).Length}B");
                }
                finally
                {
                    Directory.Delete(tempDir, recursive: true);
                }

                // Geçersiz dosya hata yönetimi testi
                bool caughtInvalid = false;
                try
                {
                    service.PredictSingle(Path.Combine(datasetPath, "olmayan_dosya.jpg"));
                }
                catch (FileNotFoundException)
                {
                    caughtInvalid = true;
                }
                Console.WriteLine($"[ERROR-HANDLING] MissingFileHandled={caughtInvalid}");

                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[EXCEPTION] {ex}");
                return 1;
            }
        }
    }
}
