using System;
using System.Collections.Generic;

namespace ImageClassifier.Models
{
    /// <summary>
    /// Eğitim veya test için seçilen etiketli görüntü veri setinin özet istatistikleri.
    /// </summary>
    public class DatasetSummary
    {
        public string RootPath { get; set; } = string.Empty;
        public int TotalImages { get; set; }
        public Dictionary<string, int> CategoryCounts { get; set; } = new();
        public List<string> Categories => new(CategoryCounts.Keys);
        public DateTime ScannedAt { get; set; } = DateTime.Now;
    }

    /// <summary>
    /// Model eğitimi tamamlandıktan sonra elde edilen doğruluk ve ortam metrikleri.
    /// </summary>
    public class TrainingMetrics
    {
        public double MicroAccuracy { get; set; }
        public double MacroAccuracy { get; set; }
        public double LogLoss { get; set; }
        public int TotalTrainingImages { get; set; }
        public int TotalValidationImages { get; set; }
        public int CategoryCount { get; set; }
        public double DurationSeconds { get; set; }
        public string DeviceInfo { get; set; } = "CPU (ResNetV250 Transfer Learning)";
        public string ModelFilePath { get; set; } = string.Empty;
    }
}
