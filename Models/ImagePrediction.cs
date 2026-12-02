using System;
using System.Collections.Generic;
using Microsoft.ML.Data;

namespace ImageClassifier.Models
{
    /// <summary>
    /// ML.NET görüntü sınıflandırma modelinin ürettiği ham tahmin çıktısı.
    /// </summary>
    public class ImagePrediction
    {
        [ColumnName("PredictedLabel")]
        public string PredictedLabel { get; set; } = string.Empty;

        [ColumnName("Score")]
        public float[] Score { get; set; } = Array.Empty<float>();
    }

    /// <summary>
    /// Tek bir sınıf için isim ve olasılık/güven skoru bilgisini taşır.
    /// </summary>
    public class ClassConfidence
    {
        public string Label { get; set; } = string.Empty;
        public float Confidence { get; set; }
        public string FormattedPercentage => $"{Confidence * 100f:F1}%";
    }

    /// <summary>
    /// Arayüzde ve toplu tahmin raporlarında gösterilecek zenginleştirilmiş sınıflandırma sonucu.
    /// </summary>
    public class ClassificationResult
    {
        public string ImagePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string PredictedLabel { get; set; } = string.Empty;
        public float TopConfidence { get; set; }
        public List<ClassConfidence> AllScores { get; set; } = new();
        public long InferenceTimeMs { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
