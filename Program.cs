using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ImageClassifier.Forms;
using ImageClassifier.Services;

namespace ImageClassifier
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana giriş noktası.
        /// --train-test: ML.NET model eğitimi ve doğrulamasını çalıştırır.
        /// --verify-services: Kayıtlı model yükleme, toplu tahmin ve dışa aktarma testlerini yapar.
        /// --generate-screenshots: Arayüzün Açık Mod, Koyu Mod ve Toplu Tahmin ekran görüntülerini otomatik üretir.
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

            if (args != null && args.Any(a => a.Equals("--generate-screenshots", StringComparison.OrdinalIgnoreCase) || a.Equals("-s", StringComparison.OrdinalIgnoreCase)))
            {
                return GenerateScreenshots();
            }

            Application.Run(new MainForm());
            return 0;
        }

        private static int GenerateScreenshots()
        {
            try
            {
                Console.WriteLine("[INFO] Ekran görüntüleri oluşturuluyor...");
                using var form = new MainForm();
                form.Size = new Size(1220, 740);
                form.StartPosition = FormStartPosition.Manual;
                form.Location = new Point(40, 40);
                form.Show();
                Application.DoEvents();
                System.Threading.Thread.Sleep(350);
                Application.DoEvents();

                string screenshotDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshots");
                Directory.CreateDirectory(screenshotDir);

                // 1. Açık Mod (Ayçiçeği örneği ile)
                form.ApplyTheme(false);
                form.ClassifyRandomSample("Aycicegi");
                form.SwitchTab(0);
                form.Refresh();
                Application.DoEvents();
                System.Threading.Thread.Sleep(250);

                using (var bmpLight = new Bitmap(form.Width, form.Height))
                {
                    form.DrawToBitmap(bmpLight, new Rectangle(0, 0, form.Width, form.Height));
                    string lightPath = Path.Combine(screenshotDir, "main_light.png");
                    bmpLight.Save(lightPath, ImageFormat.Png);
                    Console.WriteLine($"[OK] Açık mod kaydedildi: {lightPath}");
                }

                // 2. Koyu Mod (Gül örneği ile)
                form.ApplyTheme(true);
                form.ClassifyRandomSample("Gul");
                form.SwitchTab(0);
                form.Refresh();
                Application.DoEvents();
                System.Threading.Thread.Sleep(250);

                using (var bmpDark = new Bitmap(form.Width, form.Height))
                {
                    form.DrawToBitmap(bmpDark, new Rectangle(0, 0, form.Width, form.Height));
                    string darkPath = Path.Combine(screenshotDir, "main_dark.png");
                    bmpDark.Save(darkPath, ImageFormat.Png);
                    Console.WriteLine($"[OK] Koyu mod kaydedildi: {darkPath}");
                }

                // 3. Toplu Tahmin Sekmesi (Lale klasörü ile)
                form.ApplyTheme(false);
                string? dsPath = DatasetLoader.ResolveDefaultDatasetPath();
                if (dsPath != null)
                {
                    string tulipDir = Path.Combine(dsPath, "Lale");
                    if (Directory.Exists(tulipDir))
                    {
                        form.RunBatchPrediction(tulipDir, includeSubdirectories: false);
                    }
                }
                form.SwitchTab(1);
                form.Refresh();
                Application.DoEvents();
                System.Threading.Thread.Sleep(250);

                using (var bmpBatch = new Bitmap(form.Width, form.Height))
                {
                    form.DrawToBitmap(bmpBatch, new Rectangle(0, 0, form.Width, form.Height));
                    string batchPath = Path.Combine(screenshotDir, "batch_results.png");
                    bmpBatch.Save(batchPath, ImageFormat.Png);
                    Console.WriteLine($"[OK] Toplu tahmin ekran görüntüsü kaydedildi: {batchPath}");
                }

                form.Close();
                Console.WriteLine("[SUCCESS] Tüm ekran görüntüleri başarıyla üretildi.");
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[ERROR] Ekran görüntüsü üretilemedi: {ex}");
                return 1;
            }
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
