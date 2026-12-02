using Microsoft.ML.Data;

namespace ImageClassifier.Models
{
    /// <summary>
    /// ML.NET modeline giriş olarak verilen etiketli görüntü veri modeli.
    /// </summary>
    public class ImageData
    {
        [LoadColumn(0)]
        public string ImagePath { get; set; } = string.Empty;

        [LoadColumn(1)]
        public string Label { get; set; } = string.Empty;
    }

    /// <summary>
    /// ML.NET tarafından bellek içi bayt dizisi (InMemory) üzerinden sınıflandırma yapmak için kullanılan giriş modeli.
    /// </summary>
    public class InMemoryImageData
    {
        public byte[] Image { get; set; } = Array.Empty<byte>();
        public string Label { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
    }
}
