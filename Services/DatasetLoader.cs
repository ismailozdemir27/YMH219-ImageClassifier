using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ImageClassifier.Models;

namespace ImageClassifier.Services
{
    /// <summary>
    /// Etiketli görüntü klasörlerini tarayarak ML.NET eğitimi için veri listesi ve özet istatistik üreten yardımcı servis.
    /// </summary>
    public static class DatasetLoader
    {
        private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".bmp"
        };

        /// <summary>
        /// Alt klasör adlarını sınıf etiketi kabul ederek tüm geçerli görüntü dosyalarını yükler.
        /// </summary>
        public static (List<ImageData> Images, DatasetSummary Summary) LoadFromDirectory(string rootDirectory)
        {
            if (string.IsNullOrWhiteSpace(rootDirectory) || !Directory.Exists(rootDirectory))
            {
                throw new DirectoryNotFoundException($"Veri seti klasörü bulunamadı: {rootDirectory}");
            }

            var images = new List<ImageData>();
            var summary = new DatasetSummary { RootPath = rootDirectory };

            var subDirectories = Directory.GetDirectories(rootDirectory)
                                          .OrderBy(d => Path.GetFileName(d), StringComparer.OrdinalIgnoreCase);

            foreach (var categoryDir in subDirectories)
            {
                string label = Path.GetFileName(categoryDir);
                var files = Directory.GetFiles(categoryDir)
                                     .Where(f => IsSupportedImageFile(f))
                                     .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                                     .ToList();

                if (files.Count == 0) continue;

                summary.CategoryCounts[label] = files.Count;
                foreach (var file in files)
                {
                    images.Add(new ImageData
                    {
                        ImagePath = file,
                        Label = label
                    });
                }
            }

            summary.TotalImages = images.Count;
            return (images, summary);
        }

        /// <summary>
        /// Bir dosyanın desteklenen görüntü uzantısına ve geçerli boyuta sahip olup olmadığını denetler.
        /// </summary>
        public static bool IsSupportedImageFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath)) return false;

            string ext = Path.GetExtension(filePath);
            if (!SupportedExtensions.Contains(ext)) return false;

            var info = new FileInfo(filePath);
            return info.Length > 0;
        }

        /// <summary>
        /// Proje kök dizinindeki varsayılan Dataset klasörünü çalışma dizininden yukarı doğru arayarak bulur.
        /// </summary>
        public static string? ResolveDefaultDatasetPath()
        {
            var current = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            for (int i = 0; i < 6 && current != null; i++)
            {
                string candidate = Path.Combine(current.FullName, "Dataset");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }
                current = current.Parent;
            }
            return null;
        }
    }
}
