using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ImageClassifier.Models;
using ImageClassifier.Services;

namespace ImageClassifier.Forms
{
    public partial class MainForm : Form
    {
        private readonly ImageClassifierService _classifierService;
        private readonly List<ClassificationResult> _batchResults = new();
        private readonly Random _random = new();

        private ClassificationResult? _currentResult;
        private bool _isDarkMode = false;
        private bool _isTraining = false;
        private string? _datasetDirectory;
        private CancellationTokenSource? _batchCts;

        // Renk Paletleri
        private static readonly Color LightBg = Color.FromArgb(248, 250, 252);
        private static readonly Color LightCardBg = Color.White;
        private static readonly Color LightSubBg = Color.FromArgb(241, 245, 249);
        private static readonly Color LightBorder = Color.FromArgb(226, 232, 240);
        private static readonly Color LightText = Color.FromArgb(15, 23, 42);
        private static readonly Color LightSubText = Color.FromArgb(100, 116, 139);
        private static readonly Color LightAccent = Color.FromArgb(37, 99, 235);

        private static readonly Color DarkBg = Color.FromArgb(15, 23, 42);
        private static readonly Color DarkCardBg = Color.FromArgb(30, 41, 59);
        private static readonly Color DarkSubBg = Color.FromArgb(22, 31, 48);
        private static readonly Color DarkBorder = Color.FromArgb(51, 65, 85);
        private static readonly Color DarkText = Color.FromArgb(241, 245, 249);
        private static readonly Color DarkSubText = Color.FromArgb(148, 163, 184);
        private static readonly Color DarkAccent = Color.FromArgb(59, 130, 246);

        private static readonly Color SuccessColor = Color.FromArgb(22, 163, 74);
        private static readonly Color WarningColor = Color.FromArgb(217, 119, 6);

        public MainForm()
        {
            InitializeComponent();

            _classifierService = new ImageClassifierService();
            _classifierService.OnLog += msg => AppendTrainingLog(msg);
            _classifierService.OnError += msg =>
            {
                if (this.IsHandleCreated)
                {
                    this.BeginInvoke((Action)(() =>
                    {
                        lblStatus.Text = $"Hata: {msg}";
                        AppendTrainingLog($"[HATA] {msg}");
                    }));
                }
            };

            InitializeGridColumns();
            WireEvents();
            ApplyTheme(false);
            LoadInitialState();
        }

        private void InitializeGridColumns()
        {
            dgvBatchResults.Columns.Clear();
            dgvBatchResults.Columns.Add("FileName", "Dosya Adı");
            dgvBatchResults.Columns.Add("PredictedLabel", "Tahmin Edilen Kategori");
            dgvBatchResults.Columns.Add("Confidence", "Güven Skoru");
            dgvBatchResults.Columns.Add("TimeMs", "Süre");
            dgvBatchResults.Columns.Add("FullPath", "Dosya Yolu");

            dgvBatchResults.Columns["FileName"].FillWeight = 24;
            dgvBatchResults.Columns["PredictedLabel"].FillWeight = 22;
            dgvBatchResults.Columns["Confidence"].FillWeight = 14;
            dgvBatchResults.Columns["TimeMs"].FillWeight = 10;
            dgvBatchResults.Columns["FullPath"].FillWeight = 30;
        }

        private void WireEvents()
        {
            // Üst Çubuk Butonları
            btnLoadModel.Click += (s, e) => OpenLoadModelDialog();
            btnTrainQuick.Click += (s, e) => tabResults.SelectedTab = tpTraining;
            btnThemeToggle.Click += (s, e) => ToggleTheme();

            // Sol Panel Butonları
            btnSelectImage.Click += (s, e) => OpenSelectImageDialog();
            btnRandomSample.Click += (s, e) => ClassifyRandomSample();
            btnBatchPredict.Click += (s, e) =>
            {
                if (_batchCts != null)
                {
                    _batchCts.Cancel();
                    lblStatus.Text = "Toplu tahmin durduruluyor...";
                    return;
                }
                OpenBatchPredictDialog();
            };

            // Sürükle & Bırak
            pnlPreviewFrame.DragEnter += Preview_DragEnter;
            pnlPreviewFrame.DragDrop += Preview_DragDrop;
            picPreview.DragEnter += Preview_DragEnter;
            picPreview.DragDrop += Preview_DragDrop;

            // OwnerDraw Güven Skorları
            lstConfidenceBars.DrawItem += LstConfidenceBars_DrawItem;

            // Toplu Tahmin Tablo & Dışa Aktarma
            dgvBatchResults.CellDoubleClick += DgvBatchResults_CellDoubleClick;
            btnExportCsv.Click += (s, e) => ExportBatchResults("csv");
            btnExportJson.Click += (s, e) => ExportBatchResults("json");
            btnExportTxt.Click += (s, e) => ExportBatchResults("txt");
            btnClearBatch.Click += (s, e) =>
            {
                _batchResults.Clear();
                dgvBatchResults.Rows.Clear();
                lblBatchSummary.Text = "Liste temizlendi.";
            };

            // Eğitim Sekmesi
            btnBrowseDataset.Click += (s, e) =>
            {
                using var fbd = new FolderBrowserDialog { Description = "Etiketli görüntü veri seti ana klasörünü seçiniz" };
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtDatasetPath.Text = fbd.SelectedPath;
                }
            };
            btnStartTraining.Click += async (s, e) => await StartModelTrainingAsync();

            this.FormClosing += (s, e) =>
            {
                _batchCts?.Cancel();
                picPreview.Image?.Dispose();
                _classifierService.Dispose();
            };
        }

        private void LoadInitialState()
        {
            _datasetDirectory = DatasetLoader.ResolveDefaultDatasetPath();
            if (!string.IsNullOrEmpty(_datasetDirectory))
            {
                txtDatasetPath.Text = _datasetDirectory;
            }

            string defaultModelPath = ImageClassifierService.ResolveDefaultModelPath();
            if (File.Exists(defaultModelPath) && _classifierService.LoadModel(defaultModelPath))
            {
                UpdateModelStatusUi();
                // İlk açılışta varsa örnek bir görüntü göster
                if (!string.IsNullOrEmpty(_datasetDirectory))
                {
                    var sample = Directory.GetFiles(_datasetDirectory, "*.jpg", SearchOption.AllDirectories).FirstOrDefault();
                    if (sample != null)
                    {
                        ClassifyImageFile(sample, recordInHistory: false);
                    }
                }
            }
            else
            {
                lblModelInfo.Text = "Model: Yüklü değil (Eğitin veya .zip yükleyin)";
                lblStatus.Text = "Hazır - Başlamak için model yükleyin veya eğitin.";
            }
        }

        private void UpdateModelStatusUi()
        {
            if (_classifierService.IsModelLoaded)
            {
                string classesText = string.Join(", ", _classifierService.ClassLabels.Select(FormatDisplayLabel));
                lblModelInfo.Text = $"Model Hazır ({_classifierService.ClassLabels.Length} Kategori)";
                lblHeaderSubtitle.Text = $"Transfer Learning (MobileNetV2) • Kategoriler: {classesText}";
                lblStatus.Text = "Model yüklendi, sınıflandırmaya hazır.";
            }
            else
            {
                lblModelInfo.Text = "Model Yüklü Değil";
            }
        }

        #region Tekil Tahmin ve Sürükle-Bırak
        private void OpenSelectImageDialog()
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Görüntü Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar (*.*)|*.*",
                Title = "Sınıflandırılacak Görüntüyü Seçiniz"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                ClassifyImageFile(ofd.FileName);
            }
        }

        public void ClassifyRandomSample(string? preferredCategory = null)
        {
            if (string.IsNullOrEmpty(_datasetDirectory) || !Directory.Exists(_datasetDirectory))
            {
                MessageBox.Show("Varsayılan Dataset klasörü bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            SearchOption opt = SearchOption.AllDirectories;
            string searchRoot = _datasetDirectory;
            if (!string.IsNullOrEmpty(preferredCategory))
            {
                string catPath = Path.Combine(_datasetDirectory, preferredCategory);
                if (Directory.Exists(catPath))
                {
                    searchRoot = catPath;
                    opt = SearchOption.TopDirectoryOnly;
                }
            }

            var files = Directory.GetFiles(searchRoot, "*.*", opt)
                                 .Where(f => DatasetLoader.IsSupportedImageFile(f))
                                 .ToArray();

            if (files.Length == 0) return;

            string chosen = files[_random.Next(files.Length)];
            ClassifyImageFile(chosen);
        }

        public void ClassifyImageFile(string filePath, bool recordInHistory = true)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    MessageBox.Show($"Dosya bulunamadı:\n{filePath}", "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!DatasetLoader.IsSupportedImageFile(filePath))
                {
                    MessageBox.Show("Desteklenmeyen veya bozuk dosya biçimi. Lütfen geçerli bir JPG, PNG veya BMP dosyası seçin.",
                        "Geçersiz Görüntü", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // PictureBox'ı kilitlenmeden güncelle
                byte[] imgBytes = File.ReadAllBytes(filePath);
                using (var ms = new MemoryStream(imgBytes))
                {
                    var oldImg = picPreview.Image;
                    picPreview.Image = Image.FromStream(ms);
                    oldImg?.Dispose();
                }

                lblSelectedFile.Text = $"Dosya: {filePath}";

                if (!_classifierService.IsModelLoaded)
                {
                    lblPredictedClass.Text = "Model Yok";
                    lblConfidenceScore.Text = "-";
                    lblInferenceMeta.Text = "Tahmin almak için önce bir model yükleyin veya eğitin.";
                    return;
                }

                var result = _classifierService.PredictSingle(filePath);
                DisplayClassificationResult(result);

                if (recordInHistory)
                {
                    AddResultToGrid(result);
                }

                lblStatus.Text = $"Tahmin tamamlandı: {FormatDisplayLabel(result.PredictedLabel)} ({result.TopConfidence:P1})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Görüntü işlenirken hata oluştu:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Tahmin sırasında hata oluştu.";
            }
        }

        private void DisplayClassificationResult(ClassificationResult result)
        {
            _currentResult = result;

            lblPredictedClass.Text = FormatDisplayLabel(result.PredictedLabel);
            lblConfidenceScore.Text = $"{result.TopConfidence * 100f:F1}%";
            lblInferenceMeta.Text = $"Dosya: {result.FileName}  •  Çıkarım Süresi: {result.InferenceTimeMs} ms  •  Saat: {result.Timestamp:HH:mm:ss}";

            Color scoreColor = result.TopConfidence >= 0.75f
                ? SuccessColor
                : (result.TopConfidence >= 0.50f ? (_isDarkMode ? DarkAccent : LightAccent) : WarningColor);

            lblConfidenceScore.ForeColor = scoreColor;
            pnlPredictionAccent.BackColor = scoreColor;

            lstConfidenceBars.BeginUpdate();
            lstConfidenceBars.Items.Clear();
            foreach (var item in result.AllScores)
            {
                lstConfidenceBars.Items.Add(item);
            }
            lstConfidenceBars.EndUpdate();
        }

        private void Preview_DragEnter(object? sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }

        private void Preview_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
            {
                ClassifyImageFile(files[0]);
            }
        }
        #endregion

        #region Toplu Tahmin ve Dışa Aktarma
        private void OpenBatchPredictDialog()
        {
            if (!_classifierService.IsModelLoaded)
            {
                MessageBox.Show("Toplu tahmin için önce model yüklenmelidir.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var fbd = new FolderBrowserDialog
            {
                Description = "İçindeki tüm görüntülerin sınıflandırılacağı klasörü seçiniz"
            };
            if (!string.IsNullOrEmpty(_datasetDirectory))
            {
                fbd.SelectedPath = _datasetDirectory;
            }

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                _ = RunBatchPredictionAsync(fbd.SelectedPath, includeSubdirectories: true);
            }
        }

        /// <summary>
        /// Toplu tahmini arka plan iş parçacığında çalıştırır; arayüz donmaz,
        /// durum çubuğunda ilerleme gösterilir ve işlem "Taramayı Durdur" ile iptal edilebilir.
        /// </summary>
        public async Task RunBatchPredictionAsync(string folderPath, bool includeSubdirectories = true)
        {
            if (_batchCts != null || _isTraining) return;

            var cts = new CancellationTokenSource();
            _batchCts = cts;
            SetBatchRunningState(true);
            _batchResults.Clear();
            dgvBatchResults.Rows.Clear();
            lblBatchSummary.Text = "Toplu tahmin sürüyor...";
            lblStatus.Text = "Klasör taranıyor ve görüntüler sınıflandırılıyor...";

            IProgress<(int Done, int Total)> progress = new Progress<(int Done, int Total)>(p =>
            {
                if (IsDisposed || _batchCts != cts) return;
                prgBatch.Maximum = Math.Max(1, p.Total);
                prgBatch.Value = Math.Min(p.Done, prgBatch.Maximum);
                lblStatus.Text = $"Toplu tahmin: {p.Done}/{p.Total} görüntü işlendi...";
            });

            try
            {
                var results = await Task.Run(() => _classifierService.PredictBatch(
                    folderPath,
                    includeSubdirectories,
                    (done, total, _) => progress.Report((done, total)),
                    cts.Token));

                if (IsDisposed) return;
                ShowBatchResults(results);
            }
            catch (OperationCanceledException)
            {
                if (IsDisposed) return;
                lblBatchSummary.Text = "Toplu tahmin iptal edildi.";
                lblStatus.Text = "Toplu tahmin kullanıcı tarafından durduruldu.";
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                lblStatus.Text = "Toplu tahmin sırasında hata oluştu.";
                MessageBox.Show($"Toplu tahmin hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _batchCts = null;
                cts.Dispose();
                if (!IsDisposed)
                {
                    SetBatchRunningState(false);
                }
            }
        }

        /// <summary>
        /// Senkron toplu tahmin (otomatik ekran görüntüsü üretimi gibi arayüzsüz senaryolar için).
        /// </summary>
        public void RunBatchPrediction(string folderPath, bool includeSubdirectories = true)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                lblStatus.Text = "Klasör taranıyor ve görüntüler sınıflandırılıyor...";

                _batchResults.Clear();
                dgvBatchResults.Rows.Clear();

                var results = _classifierService.PredictBatch(folderPath, includeSubdirectories);
                ShowBatchResults(results);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Toplu tahmin hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ShowBatchResults(List<ClassificationResult> results)
        {
            dgvBatchResults.SuspendLayout();
            try
            {
                foreach (var r in results)
                {
                    AddResultToGrid(r);
                }
            }
            finally
            {
                dgvBatchResults.ResumeLayout();
            }

            if (results.Count > 0)
            {
                ClassifyImageFile(results[0].ImagePath, recordInHistory: false);
            }

            double avgConf = results.Count > 0 ? results.Average(r => r.TopConfidence) * 100.0 : 0.0;
            lblBatchSummary.Text = $"{results.Count} görüntü • Ort. Güven: %{avgConf:F1}";
            lblStatus.Text = $"Toplu tahmin tamamlandı: {results.Count} görüntü.";
            tabResults.SelectedTab = tpBatchResults;
        }

        private void SetBatchRunningState(bool running)
        {
            Cursor = running ? Cursors.AppStarting : Cursors.Default;

            btnSelectImage.Enabled = !running;
            btnRandomSample.Enabled = !running;
            btnLoadModel.Enabled = !running;
            btnStartTraining.Enabled = !running && !_isTraining;
            btnExportCsv.Enabled = !running;
            btnExportJson.Enabled = !running;
            btnExportTxt.Enabled = !running;
            btnClearBatch.Enabled = !running;
            pnlPreviewFrame.AllowDrop = !running;
            picPreview.AllowDrop = !running;

            // Tarama sırasında aynı buton "Durdur" olarak çalışır
            btnBatchPredict.Text = running ? "Taramayı Durdur" : "Klasör Tara (Toplu)";
            btnBatchPredict.IconGlyph = running ? "" : "";
            btnBatchPredict.Variant = running ? ButtonVariant.Danger : ButtonVariant.Secondary;
            ApplyButtonPalette(btnBatchPredict);

            prgBatch.Value = 0;
            prgBatch.Visible = running;
        }

        private void AddResultToGrid(ClassificationResult result)
        {
            _batchResults.Add(result);
            int rowIdx = dgvBatchResults.Rows.Add(
                result.FileName,
                FormatDisplayLabel(result.PredictedLabel),
                $"%{result.TopConfidence * 100f:F1}",
                $"{result.InferenceTimeMs} ms",
                result.ImagePath
            );
            dgvBatchResults.Rows[rowIdx].Tag = result;
        }

        private void DgvBatchResults_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvBatchResults.Rows[e.RowIndex].Tag is ClassificationResult res && File.Exists(res.ImagePath))
            {
                ClassifyImageFile(res.ImagePath, recordInHistory: false);
            }
        }

        private void ExportBatchResults(string format)
        {
            if (_batchResults.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak tahmin sonucu bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string filter = format switch
            {
                "csv" => "CSV Dosyası (*.csv)|*.csv",
                "json" => "JSON Dosyası (*.json)|*.json",
                _ => "Metin Raporu (*.txt)|*.txt"
            };

            using var sfd = new SaveFileDialog
            {
                Filter = filter,
                FileName = $"ImageClassifier_Rapor_{DateTime.Now:yyyyMMdd_HHmm}.{format}",
                Title = "Tahmin Sonuçlarını Kaydet"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    switch (format)
                    {
                        case "csv": ReportExportService.ExportToCsv(_batchResults, sfd.FileName); break;
                        case "json": ReportExportService.ExportToJson(_batchResults, sfd.FileName); break;
                        default: ReportExportService.ExportToTxt(_batchResults, sfd.FileName); break;
                    }
                    MessageBox.Show($"Rapor başarıyla kaydedildi:\n{sfd.FileName}", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Rapor kaydedilirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        #endregion

        #region Model Eğitimi ve Yükleme
        private void OpenLoadModelDialog()
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "ML.NET Model Dosyası (*.zip)|*.zip",
                Title = "Eğitilmiş ML.NET Modelini Seçiniz"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (_classifierService.LoadModel(ofd.FileName))
                {
                    UpdateModelStatusUi();
                    MessageBox.Show("Model başarıyla yüklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private async Task StartModelTrainingAsync()
        {
            if (_isTraining) return;

            string datasetPath = txtDatasetPath.Text.Trim();
            if (string.IsNullOrEmpty(datasetPath) || !Directory.Exists(datasetPath))
            {
                MessageBox.Show("Lütfen geçerli bir eğitim veri seti klasörü seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isTraining = true;
            btnStartTraining.Enabled = false;
            btnSelectImage.Enabled = false;
            btnRandomSample.Enabled = false;
            btnLoadModel.Enabled = false;
            btnBatchPredict.Enabled = false;
            txtTrainingLog.Clear();

            int epochs = (int)numEpochs.Value;
            string outputModelPath = ImageClassifierService.ResolveDefaultModelPath();

            lblStatus.Text = "Model eğitimi başlatıldı... Lütfen bekleyiniz.";
            lblTrainingMetrics.Text = "Eğitim devam ediyor (MobileNetV2 Transfer Learning)...";

            try
            {
                var metrics = await Task.Run(() => _classifierService.TrainModel(datasetPath, outputModelPath, epochs: epochs));

                UpdateModelStatusUi();
                lblTrainingMetrics.Text = $"Doğruluk: {metrics.MicroAccuracy:P2} | Makro: {metrics.MacroAccuracy:P2} | Süre: {metrics.DurationSeconds:F1} sn | Sınıflar: {metrics.CategoryCount}";
                lblStatus.Text = $"Eğitim tamamlandı! Doğruluk: {metrics.MicroAccuracy:P2}";
                MessageBox.Show(
                    $"Model eğitimi başarıyla tamamlandı!\n\nDoğrulama Doğruluğu: {metrics.MicroAccuracy:P2}\nSüre: {metrics.DurationSeconds:F1} saniye\nModel Yolu: {metrics.ModelFilePath}",
                    "Eğitim Tamamlandı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblTrainingMetrics.Text = $"Eğitim hatası: {ex.Message}";
                lblStatus.Text = "Model eğitimi başarısız oldu.";
                MessageBox.Show($"Model eğitilirken hata oluştu:\n{ex.Message}", "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isTraining = false;
                btnStartTraining.Enabled = true;
                btnSelectImage.Enabled = true;
                btnRandomSample.Enabled = true;
                btnLoadModel.Enabled = true;
                btnBatchPredict.Enabled = true;
            }
        }

        private void AppendTrainingLog(string message)
        {
            if (!this.IsHandleCreated || this.IsDisposed) return;

            this.BeginInvoke((Action)(() =>
            {
                if (txtTrainingLog.IsDisposed) return;
                txtTrainingLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
            }));
        }
        #endregion

        #region Güven Skoru Barları Çizimi (OwnerDraw)
        private void LstConfidenceBars_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstConfidenceBars.Items.Count) return;
            if (lstConfidenceBars.Items[e.Index] is not ClassConfidence item) return;

            Color cardBg = _isDarkMode ? DarkCardBg : LightCardBg;
            Color trackBg = _isDarkMode ? Color.FromArgb(51, 65, 85) : Color.FromArgb(226, 232, 240);
            Color textColor = _isDarkMode ? DarkText : LightText;
            Color accentColor = e.Index == 0
                ? (item.Confidence >= 0.70f ? SuccessColor : (_isDarkMode ? DarkAccent : LightAccent))
                : (_isDarkMode ? Color.FromArgb(100, 116, 139) : Color.FromArgb(148, 163, 184));

            using (var bgBrush = new SolidBrush(cardBg))
            {
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            }

            int padX = e.Bounds.X + 8;
            int padY = e.Bounds.Y + 8;
            int barWidth = Math.Max(100, e.Bounds.Width - 20);

            string displayLabel = FormatDisplayLabel(item.Label);
            FontStyle labelStyle = e.Index == 0 ? FontStyle.Bold : FontStyle.Regular;

            using (var fontLabel = new Font("Segoe UI", 10F, labelStyle))
            using (var textBrush = new SolidBrush(textColor))
            {
                e.Graphics.DrawString(displayLabel, fontLabel, textBrush, padX, padY);

                var pctSize = e.Graphics.MeasureString(item.FormattedPercentage, fontLabel);
                using var pctBrush = new SolidBrush(e.Index == 0 ? accentColor : textColor);
                e.Graphics.DrawString(item.FormattedPercentage, fontLabel, pctBrush, padX + barWidth - pctSize.Width, padY);
            }

            // Progress Bar Track
            int barY = padY + 26;
            int barHeight = 16;
            using (var trackBrush = new SolidBrush(trackBg))
            {
                e.Graphics.FillRectangle(trackBrush, padX, barY, barWidth, barHeight);
            }

            // Progress Bar Fill
            float clamped = Math.Clamp(item.Confidence, 0f, 1f);
            int fillW = Math.Max(2, (int)(barWidth * clamped));
            using (var fillBrush = new SolidBrush(accentColor))
            {
                e.Graphics.FillRectangle(fillBrush, padX, barY, fillW, barHeight);
            }
        }
        #endregion

        #region Tema ve Yardımcılar
        public void SwitchTab(int tabIndex)
        {
            if (tabIndex >= 0 && tabIndex < tabResults.TabCount)
            {
                tabResults.SelectedIndex = tabIndex;
            }
        }

        public void ToggleTheme()
        {
            ApplyTheme(!_isDarkMode);
        }

        public void ApplyTheme(bool isDark)
        {
            _isDarkMode = isDark;

            Color bg = isDark ? DarkBg : LightBg;
            Color card = isDark ? DarkCardBg : LightCardBg;
            Color subBg = isDark ? DarkSubBg : LightSubBg;
            Color text = isDark ? DarkText : LightText;
            Color subText = isDark ? DarkSubText : LightSubText;
            Color border = isDark ? DarkBorder : LightBorder;
            Color accent = isDark ? DarkAccent : LightAccent;

            this.BackColor = bg;
            this.ForeColor = text;

            pnlTopBar.BackColor = card;
            lblHeaderTitle.ForeColor = text;
            lblHeaderSubtitle.ForeColor = subText;

            btnThemeToggle.Text = isDark ? "Açık Mod" : "Koyu Mod";
            btnThemeToggle.IconGlyph = isDark ? "" : "";

            pnlMainBody.BackColor = bg;
            pnlLeft.BackColor = bg;
            pnlPreviewFrame.BackColor = card;
            picPreview.BackColor = subBg;
            lblDropHint.ForeColor = subText;
            lblSelectedFile.ForeColor = subText;

            pnlRight.BackColor = bg;
            pnlPredictionCard.BackColor = card;
            lblPredictionCaption.ForeColor = subText;
            lblPredictedClass.ForeColor = text;
            lblInferenceMeta.ForeColor = subText;

            if (_currentResult == null)
            {
                pnlPredictionAccent.BackColor = accent;
                lblConfidenceScore.ForeColor = accent;
            }
            else
            {
                DisplayClassificationResult(_currentResult);
            }

            tpConfidenceScores.BackColor = card;
            lstConfidenceBars.BackColor = card;
            lstConfidenceBars.ForeColor = text;

            tpBatchResults.BackColor = card;
            pnlBatchToolbar.BackColor = card;
            lblBatchSummary.ForeColor = text;

            dgvBatchResults.BackgroundColor = card;
            dgvBatchResults.GridColor = border;
            dgvBatchResults.DefaultCellStyle.BackColor = card;
            dgvBatchResults.DefaultCellStyle.ForeColor = text;
            dgvBatchResults.DefaultCellStyle.SelectionBackColor = isDark ? Color.FromArgb(30, 58, 110) : Color.FromArgb(224, 238, 255);
            dgvBatchResults.DefaultCellStyle.SelectionForeColor = text;
            dgvBatchResults.ColumnHeadersDefaultCellStyle.BackColor = subBg;
            dgvBatchResults.ColumnHeadersDefaultCellStyle.ForeColor = text;
            dgvBatchResults.EnableHeadersVisualStyles = false;

            tpTraining.BackColor = card;
            pnlTrainConfig.BackColor = card;
            lblDatasetFolder.ForeColor = text;
            lblEpochs.ForeColor = text;
            lblTrainingMetrics.ForeColor = text;
            txtDatasetPath.BackColor = subBg;
            txtDatasetPath.ForeColor = text;
            numEpochs.BackColor = subBg;
            numEpochs.ForeColor = text;
            txtTrainingLog.BackColor = subBg;
            txtTrainingLog.ForeColor = text;

            statusStrip.BackColor = card;
            statusStrip.ForeColor = subText;

            foreach (var btn in AllButtons())
            {
                ApplyButtonPalette(btn);
            }

            lstConfidenceBars.Invalidate();
        }

        private IEnumerable<ModernButton> AllButtons()
        {
            return new[]
            {
                btnLoadModel, btnTrainQuick, btnThemeToggle,
                btnSelectImage, btnRandomSample, btnBatchPredict,
                btnExportCsv, btnExportJson, btnExportTxt, btnClearBatch,
                btnBrowseDataset, btnStartTraining
            };
        }

        /// <summary>
        /// Butonun türüne (Birincil / İkincil / Tehlike) ve aktif temaya göre
        /// normal, üzerine gelme, basılma ve pasif durum renklerini uygular.
        /// </summary>
        private void ApplyButtonPalette(ModernButton btn)
        {
            bool d = _isDarkMode;
            Color disabledBack = d ? Color.FromArgb(30, 41, 59) : Color.FromArgb(241, 245, 249);
            Color disabledText = d ? Color.FromArgb(100, 116, 139) : Color.FromArgb(148, 163, 184);

            switch (btn.Variant)
            {
                case ButtonVariant.Primary:
                    btn.SetPalette(
                        normal: d ? DarkAccent : LightAccent,
                        hover: d ? Color.FromArgb(37, 99, 235) : Color.FromArgb(29, 78, 216),
                        pressed: d ? Color.FromArgb(29, 78, 216) : Color.FromArgb(30, 64, 175),
                        text: Color.White,
                        border: d ? DarkAccent : LightAccent,
                        disabledBack: disabledBack,
                        disabledText: disabledText);
                    break;

                case ButtonVariant.Danger:
                    btn.SetPalette(
                        normal: d ? DarkCardBg : LightCardBg,
                        hover: d ? Color.FromArgb(69, 26, 26) : Color.FromArgb(254, 242, 242),
                        pressed: d ? Color.FromArgb(91, 33, 33) : Color.FromArgb(254, 226, 226),
                        text: d ? Color.FromArgb(248, 113, 113) : Color.FromArgb(220, 38, 38),
                        border: d ? Color.FromArgb(127, 29, 29) : Color.FromArgb(254, 202, 202),
                        disabledBack: disabledBack,
                        disabledText: disabledText);
                    break;

                default:
                    btn.SetPalette(
                        normal: d ? DarkCardBg : LightCardBg,
                        hover: d ? Color.FromArgb(51, 65, 85) : Color.FromArgb(239, 246, 255),
                        pressed: d ? Color.FromArgb(71, 85, 105) : Color.FromArgb(219, 234, 254),
                        text: d ? DarkText : LightText,
                        border: d ? DarkBorder : Color.FromArgb(203, 213, 225),
                        disabledBack: disabledBack,
                        disabledText: disabledText);
                    break;
            }
        }

        private static string FormatDisplayLabel(string rawLabel)
        {
            return rawLabel switch
            {
                "Aycicegi" => "Ayçiçeği (Aycicegi)",
                "Gul" => "Gül (Gul)",
                "Lale" => "Lale",
                "Papatya" => "Papatya",
                _ => rawLabel
            };
        }
        #endregion
    }
}
