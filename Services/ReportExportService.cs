using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using ImageClassifier.Models;

namespace ImageClassifier.Services
{
    /// <summary>
    /// Tekil veya toplu görüntü sınıflandırma sonuçlarını CSV, JSON ve TXT formatlarında dışa aktaran servis.
    /// </summary>
    public static class ReportExportService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        /// <summary>
        /// Tahmin sonuçlarını Excel uyumlu UTF-8 BOM CSV dosyası olarak dışa aktarır.
        /// </summary>
        public static void ExportToCsv(IReadOnlyList<ClassificationResult> results, string destinationPath)
        {
            if (results == null) throw new ArgumentNullException(nameof(results));

            using var writer = new StreamWriter(destinationPath, false, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
            writer.WriteLine("Dosya Adı;Tahmin Edilen Kategori;Güven Skoru (%);Süre (ms);Tarih;Tam Dosya Yolu");

            foreach (var r in results)
            {
                string safeFile = EscapeCsv(r.FileName);
                string safeLabel = EscapeCsv(r.PredictedLabel);
                string safePath = EscapeCsv(r.ImagePath);
                writer.WriteLine($"{safeFile};{safeLabel};{r.TopConfidence * 100f:F2};{r.InferenceTimeMs};{r.Timestamp:dd.MM.yyyy HH:mm:ss};{safePath}");
            }
        }

        /// <summary>
        /// Tahmin sonuçlarını JSON formatında dışa aktarır.
        /// </summary>
        public static void ExportToJson(IReadOnlyList<ClassificationResult> results, string destinationPath)
        {
            if (results == null) throw new ArgumentNullException(nameof(results));

            string json = JsonSerializer.Serialize(results, JsonOptions);
            File.WriteAllText(destinationPath, json, Encoding.UTF8);
        }

        /// <summary>
        /// Tahmin sonuçlarını okunaklı düz metin (.txt) raporu olarak dışa aktarır.
        /// </summary>
        public static void ExportToTxt(
            IReadOnlyList<ClassificationResult> results,
            string destinationPath,
            string studentInfo = "İsmail Özdemir - 250541109")
        {
            if (results == null) throw new ArgumentNullException(nameof(results));

            using var writer = new StreamWriter(destinationPath, false, Encoding.UTF8);
            writer.WriteLine("================================================================================");
            writer.WriteLine("YMH 219 - ML.NET GÖRÜNTÜ SINIFLANDIRMA TAHMİN RAPORU");
            writer.WriteLine($"Öğrenci       : {studentInfo}");
            writer.WriteLine($"Rapor Tarihi  : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
            writer.WriteLine($"Toplam Kayıt  : {results.Count}");
            writer.WriteLine("================================================================================");
            writer.WriteLine();

            for (int i = 0; i < results.Count; i++)
            {
                var r = results[i];
                writer.WriteLine($"[{i + 1:D2}] Dosya   : {r.FileName}");
                writer.WriteLine($"     Tahmin  : {r.PredictedLabel} (Güven: %{r.TopConfidence * 100f:F2} | Süre: {r.InferenceTimeMs} ms)");
                if (r.AllScores.Count > 0)
                {
                    string dist = string.Join(" | ", r.AllScores.Select(s => $"{s.Label}: {s.FormattedPercentage}"));
                    writer.WriteLine($"     Dağılım : {dist}");
                }
                writer.WriteLine("--------------------------------------------------------------------------------");
            }
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }
            return value;
        }
    }
}
