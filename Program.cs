using System;
using System.Windows.Forms;

namespace ImageClassifier
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana giriş noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using var placeholderForm = new Form
            {
                Text = "YMH 219 - ML.NET Görüntü Sınıflandırma (Kurulum Aşaması) | İsmail Özdemir (250541109)",
                Width = 800,
                Height = 480,
                StartPosition = FormStartPosition.CenterScreen
            };

            Application.Run(placeholderForm);
        }
    }
}
