namespace ImageClassifier.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        // Üst Başlık ve Kontrol Çubuğu
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;
        private System.Windows.Forms.Panel pnlTopActions;
        private ImageClassifier.Forms.ModernButton btnLoadModel;
        private ImageClassifier.Forms.ModernButton btnTrainQuick;
        private ImageClassifier.Forms.ModernButton btnThemeToggle;

        // Ana Bölme (Sol Önizleme + Sağ Sonuçlar)
        private System.Windows.Forms.Panel pnlMainBody;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Panel pnlPreviewFrame;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Label lblDropHint;
        private System.Windows.Forms.Label lblSelectedFile;
        private System.Windows.Forms.Panel pnlLeftButtons;
        private ImageClassifier.Forms.ModernButton btnSelectImage;
        private System.Windows.Forms.TableLayoutPanel tblLeftSubButtons;
        private ImageClassifier.Forms.ModernButton btnRandomSample;
        private ImageClassifier.Forms.ModernButton btnBatchPredict;

        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlPredictionCard;
        private System.Windows.Forms.Panel pnlPredictionAccent;
        private System.Windows.Forms.Label lblPredictionCaption;
        private System.Windows.Forms.Label lblPredictedClass;
        private System.Windows.Forms.Label lblConfidenceScore;
        private System.Windows.Forms.Label lblInferenceMeta;

        private System.Windows.Forms.TabControl tabResults;
        private System.Windows.Forms.TabPage tpConfidenceScores;
        private System.Windows.Forms.ListBox lstConfidenceBars;

        private System.Windows.Forms.TabPage tpBatchResults;
        private System.Windows.Forms.Panel pnlBatchToolbar;
        private System.Windows.Forms.FlowLayoutPanel flpBatchButtons;
        private System.Windows.Forms.Label lblBatchSummary;
        private ImageClassifier.Forms.ModernButton btnExportCsv;
        private ImageClassifier.Forms.ModernButton btnExportJson;
        private ImageClassifier.Forms.ModernButton btnExportTxt;
        private ImageClassifier.Forms.ModernButton btnClearBatch;
        private System.Windows.Forms.DataGridView dgvBatchResults;

        private System.Windows.Forms.TabPage tpTraining;
        private System.Windows.Forms.Panel pnlTrainConfig;
        private System.Windows.Forms.Label lblDatasetFolder;
        private System.Windows.Forms.TextBox txtDatasetPath;
        private ImageClassifier.Forms.ModernButton btnBrowseDataset;
        private System.Windows.Forms.Label lblEpochs;
        private System.Windows.Forms.NumericUpDown numEpochs;
        private ImageClassifier.Forms.ModernButton btnStartTraining;
        private System.Windows.Forms.Label lblTrainingMetrics;
        private System.Windows.Forms.TextBox txtTrainingLog;

        // Durum Çubuğu
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripStatusLabel lblModelInfo;
        private System.Windows.Forms.ToolStripStatusLabel lblStudentInfo;
        private System.Windows.Forms.ToolStripProgressBar prgBatch;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.pnlTopActions = new System.Windows.Forms.Panel();
            this.btnLoadModel = new ImageClassifier.Forms.ModernButton();
            this.btnTrainQuick = new ImageClassifier.Forms.ModernButton();
            this.btnThemeToggle = new ImageClassifier.Forms.ModernButton();

            this.pnlMainBody = new System.Windows.Forms.Panel();
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.pnlPreviewFrame = new System.Windows.Forms.Panel();
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.lblDropHint = new System.Windows.Forms.Label();
            this.lblSelectedFile = new System.Windows.Forms.Label();
            this.pnlLeftButtons = new System.Windows.Forms.Panel();
            this.btnSelectImage = new ImageClassifier.Forms.ModernButton();
            this.tblLeftSubButtons = new System.Windows.Forms.TableLayoutPanel();
            this.btnRandomSample = new ImageClassifier.Forms.ModernButton();
            this.btnBatchPredict = new ImageClassifier.Forms.ModernButton();

            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlPredictionCard = new System.Windows.Forms.Panel();
            this.pnlPredictionAccent = new System.Windows.Forms.Panel();
            this.lblPredictionCaption = new System.Windows.Forms.Label();
            this.lblPredictedClass = new System.Windows.Forms.Label();
            this.lblConfidenceScore = new System.Windows.Forms.Label();
            this.lblInferenceMeta = new System.Windows.Forms.Label();

            this.tabResults = new System.Windows.Forms.TabControl();
            this.tpConfidenceScores = new System.Windows.Forms.TabPage();
            this.lstConfidenceBars = new System.Windows.Forms.ListBox();

            this.tpBatchResults = new System.Windows.Forms.TabPage();
            this.pnlBatchToolbar = new System.Windows.Forms.Panel();
            this.flpBatchButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBatchSummary = new System.Windows.Forms.Label();
            this.btnExportCsv = new ImageClassifier.Forms.ModernButton();
            this.btnExportJson = new ImageClassifier.Forms.ModernButton();
            this.btnExportTxt = new ImageClassifier.Forms.ModernButton();
            this.btnClearBatch = new ImageClassifier.Forms.ModernButton();
            this.dgvBatchResults = new System.Windows.Forms.DataGridView();

            this.tpTraining = new System.Windows.Forms.TabPage();
            this.pnlTrainConfig = new System.Windows.Forms.Panel();
            this.lblDatasetFolder = new System.Windows.Forms.Label();
            this.txtDatasetPath = new System.Windows.Forms.TextBox();
            this.btnBrowseDataset = new ImageClassifier.Forms.ModernButton();
            this.lblEpochs = new System.Windows.Forms.Label();
            this.numEpochs = new System.Windows.Forms.NumericUpDown();
            this.btnStartTraining = new ImageClassifier.Forms.ModernButton();
            this.lblTrainingMetrics = new System.Windows.Forms.Label();
            this.txtTrainingLog = new System.Windows.Forms.TextBox();

            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblModelInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStudentInfo = new System.Windows.Forms.ToolStripStatusLabel();
            this.prgBatch = new System.Windows.Forms.ToolStripProgressBar();

            this.pnlTopBar.SuspendLayout();
            this.pnlTopActions.SuspendLayout();
            this.pnlMainBody.SuspendLayout();
            this.pnlLeft.SuspendLayout();
            this.pnlPreviewFrame.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.pnlLeftButtons.SuspendLayout();
            this.tblLeftSubButtons.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlPredictionCard.SuspendLayout();
            this.tabResults.SuspendLayout();
            this.tpConfidenceScores.SuspendLayout();
            this.tpBatchResults.SuspendLayout();
            this.pnlBatchToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBatchResults)).BeginInit();
            this.tpTraining.SuspendLayout();
            this.pnlTrainConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEpochs)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            // ----------------------------------------------------
            // pnlTopBar
            // ----------------------------------------------------
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Height = 68;
            this.pnlTopBar.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.pnlTopBar.Controls.Add(this.pnlTopActions);
            this.pnlTopBar.Controls.Add(this.lblHeaderSubtitle);
            this.pnlTopBar.Controls.Add(this.lblHeaderTitle);

            this.lblHeaderTitle.Text = "ML.NET Görüntü Sınıflandırma (Image Classifier)";
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.Location = new System.Drawing.Point(16, 10);
            this.lblHeaderTitle.AutoSize = true;

            this.lblHeaderSubtitle.Text = "Transfer Learning (MobileNetV2) • 4 Kategori • Tekil & Toplu Görüntü Analizi";
            this.lblHeaderSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHeaderSubtitle.Location = new System.Drawing.Point(18, 38);
            this.lblHeaderSubtitle.AutoSize = true;

            this.pnlTopActions.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlTopActions.Width = 420;
            this.pnlTopActions.Controls.Add(this.btnLoadModel);
            this.pnlTopActions.Controls.Add(this.btnTrainQuick);
            this.pnlTopActions.Controls.Add(this.btnThemeToggle);

            this.btnLoadModel.Text = "Model Yükle";
            this.btnLoadModel.IconGlyph = "";
            this.btnLoadModel.Variant = ImageClassifier.Forms.ButtonVariant.Secondary;
            this.btnLoadModel.Location = new System.Drawing.Point(6, 7);
            this.btnLoadModel.Size = new System.Drawing.Size(138, 36);
            this.btnLoadModel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.btnTrainQuick.Text = "Model Eğit";
            this.btnTrainQuick.IconGlyph = "";
            this.btnTrainQuick.Variant = ImageClassifier.Forms.ButtonVariant.Secondary;
            this.btnTrainQuick.Location = new System.Drawing.Point(152, 7);
            this.btnTrainQuick.Size = new System.Drawing.Size(128, 36);
            this.btnTrainQuick.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.btnThemeToggle.Text = "Koyu Mod";
            this.btnThemeToggle.IconGlyph = "";
            this.btnThemeToggle.Variant = ImageClassifier.Forms.ButtonVariant.Secondary;
            this.btnThemeToggle.Location = new System.Drawing.Point(288, 7);
            this.btnThemeToggle.Size = new System.Drawing.Size(124, 36);
            this.btnThemeToggle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            // ----------------------------------------------------
            // pnlMainBody
            // ----------------------------------------------------
            this.pnlMainBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainBody.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.pnlMainBody.Controls.Add(this.pnlRight);
            this.pnlMainBody.Controls.Add(this.pnlLeft);

            // ----------------------------------------------------
            // pnlLeft (Görüntü Seçimi & Önizleme)
            // ----------------------------------------------------
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Width = 460;
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlLeft.Controls.Add(this.pnlPreviewFrame);
            this.pnlLeft.Controls.Add(this.lblSelectedFile);
            this.pnlLeft.Controls.Add(this.pnlLeftButtons);

            this.pnlPreviewFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPreviewFrame.Padding = new System.Windows.Forms.Padding(6);
            this.pnlPreviewFrame.AllowDrop = true;
            this.pnlPreviewFrame.Controls.Add(this.picPreview);
            this.pnlPreviewFrame.Controls.Add(this.lblDropHint);

            this.picPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPreview.AllowDrop = true;

            this.lblDropHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblDropHint.Height = 24;
            this.lblDropHint.Text = "İpucu: Görüntüyü bu alana sürükleyip bırakabilirsiniz";
            this.lblDropHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblDropHint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblSelectedFile.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSelectedFile.Height = 28;
            this.lblSelectedFile.Text = "Dosya seçilmedi";
            this.lblSelectedFile.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSelectedFile.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSelectedFile.AutoEllipsis = true;

            this.pnlLeftButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLeftButtons.Height = 108;
            this.pnlLeftButtons.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.pnlLeftButtons.Controls.Add(this.tblLeftSubButtons);
            this.pnlLeftButtons.Controls.Add(this.btnSelectImage);

            this.btnSelectImage.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSelectImage.Height = 46;
            this.btnSelectImage.Text = "Görüntü Seç ve Tahmin Et...";
            this.btnSelectImage.IconGlyph = "";
            this.btnSelectImage.Variant = ImageClassifier.Forms.ButtonVariant.Primary;
            this.btnSelectImage.CornerRadius = 10;
            this.btnSelectImage.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);

            this.tblLeftSubButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tblLeftSubButtons.Height = 44;
            this.tblLeftSubButtons.ColumnCount = 2;
            this.tblLeftSubButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblLeftSubButtons.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblLeftSubButtons.Controls.Add(this.btnRandomSample, 0, 0);
            this.tblLeftSubButtons.Controls.Add(this.btnBatchPredict, 1, 0);

            this.btnRandomSample.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRandomSample.Margin = new System.Windows.Forms.Padding(0, 2, 5, 2);
            this.btnRandomSample.Text = "Rastgele Örnek Test";
            this.btnRandomSample.IconGlyph = "";
            this.btnRandomSample.Variant = ImageClassifier.Forms.ButtonVariant.Secondary;
            this.btnRandomSample.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

            this.btnBatchPredict.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBatchPredict.Margin = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.btnBatchPredict.Text = "Klasör Tara (Toplu)";
            this.btnBatchPredict.IconGlyph = "";
            this.btnBatchPredict.Variant = ImageClassifier.Forms.ButtonVariant.Secondary;
            this.btnBatchPredict.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

            // ----------------------------------------------------
            // pnlRight (Tahmin Kartı + Sekmeler)
            // ----------------------------------------------------
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Controls.Add(this.tabResults);
            this.pnlRight.Controls.Add(this.pnlPredictionCard);

            // pnlPredictionCard
            this.pnlPredictionCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPredictionCard.Height = 112;
            this.pnlPredictionCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.pnlPredictionCard.Controls.Add(this.lblInferenceMeta);
            this.pnlPredictionCard.Controls.Add(this.lblConfidenceScore);
            this.pnlPredictionCard.Controls.Add(this.lblPredictedClass);
            this.pnlPredictionCard.Controls.Add(this.lblPredictionCaption);
            this.pnlPredictionCard.Controls.Add(this.pnlPredictionAccent);

            this.pnlPredictionAccent.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlPredictionAccent.Width = 6;

            this.lblPredictionCaption.Text = "TAHMİN EDİLEN KATEGORİ";
            this.lblPredictionCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPredictionCaption.Location = new System.Drawing.Point(20, 12);
            this.lblPredictionCaption.AutoSize = true;

            this.lblPredictedClass.Text = "-";
            this.lblPredictedClass.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblPredictedClass.Location = new System.Drawing.Point(18, 32);
            this.lblPredictedClass.AutoSize = true;

            this.lblConfidenceScore.Text = "%0.0";
            this.lblConfidenceScore.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblConfidenceScore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblConfidenceScore.Location = new System.Drawing.Point(480, 26);
            this.lblConfidenceScore.Size = new System.Drawing.Size(170, 44);
            this.lblConfidenceScore.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblInferenceMeta.Text = "Görüntü seçildiğinde olasılık değerleri hesaplanır.";
            this.lblInferenceMeta.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblInferenceMeta.Location = new System.Drawing.Point(20, 80);
            this.lblInferenceMeta.AutoSize = true;

            // tabResults
            this.tabResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabResults.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabResults.Padding = new System.Drawing.Point(12, 6);
            this.tabResults.Controls.Add(this.tpConfidenceScores);
            this.tabResults.Controls.Add(this.tpBatchResults);
            this.tabResults.Controls.Add(this.tpTraining);

            // Sekme 1: Güven Skorları (OwnerDraw Barlar)
            this.tpConfidenceScores.Text = "Güven Skorları";
            this.tpConfidenceScores.Padding = new System.Windows.Forms.Padding(8);
            this.tpConfidenceScores.Controls.Add(this.lstConfidenceBars);

            this.lstConfidenceBars.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstConfidenceBars.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstConfidenceBars.ItemHeight = 64;
            this.lstConfidenceBars.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstConfidenceBars.SelectionMode = System.Windows.Forms.SelectionMode.None;

            // Sekme 2: Toplu Tahmin Tablosu
            this.tpBatchResults.Text = "Toplu Tahmin & Rapor";
            this.tpBatchResults.Padding = new System.Windows.Forms.Padding(8);
            this.tpBatchResults.Controls.Add(this.dgvBatchResults);
            this.tpBatchResults.Controls.Add(this.pnlBatchToolbar);

            this.pnlBatchToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBatchToolbar.Height = 46;
            this.pnlBatchToolbar.Controls.Add(this.lblBatchSummary);
            this.pnlBatchToolbar.Controls.Add(this.flpBatchButtons);

            this.flpBatchButtons.Dock = System.Windows.Forms.DockStyle.Right;
            this.flpBatchButtons.AutoSize = true;
            this.flpBatchButtons.WrapContents = false;
            this.flpBatchButtons.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flpBatchButtons.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.flpBatchButtons.Controls.Add(this.btnExportCsv);
            this.flpBatchButtons.Controls.Add(this.btnExportJson);
            this.flpBatchButtons.Controls.Add(this.btnExportTxt);
            this.flpBatchButtons.Controls.Add(this.btnClearBatch);

            this.lblBatchSummary.Text = "Henüz toplu tahmin yapılmadı.";
            this.lblBatchSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBatchSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblBatchSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.btnExportCsv.Text = "CSV";
            this.btnExportCsv.IconGlyph = "";
            this.btnExportCsv.Variant = ImageClassifier.Forms.ButtonVariant.Secondary;
            this.btnExportCsv.Size = new System.Drawing.Size(72, 32);
            this.btnExportCsv.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnExportCsv.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);

            this.btnExportJson.Text = "JSON";
            this.btnExportJson.IconGlyph = "";
            this.btnExportJson.Variant = ImageClassifier.Forms.ButtonVariant.Secondary;
            this.btnExportJson.Size = new System.Drawing.Size(80, 32);
            this.btnExportJson.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnExportJson.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);

            this.btnExportTxt.Text = "TXT";
            this.btnExportTxt.IconGlyph = "";
            this.btnExportTxt.Variant = ImageClassifier.Forms.ButtonVariant.Secondary;
            this.btnExportTxt.Size = new System.Drawing.Size(72, 32);
            this.btnExportTxt.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.btnExportTxt.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);

            this.btnClearBatch.Text = "Temizle";
            this.btnClearBatch.IconGlyph = "";
            this.btnClearBatch.Variant = ImageClassifier.Forms.ButtonVariant.Danger;
            this.btnClearBatch.Size = new System.Drawing.Size(94, 32);
            this.btnClearBatch.Margin = new System.Windows.Forms.Padding(0);
            this.btnClearBatch.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);

            this.dgvBatchResults.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvBatchResults.AllowUserToAddRows = false;
            this.dgvBatchResults.AllowUserToDeleteRows = false;
            this.dgvBatchResults.ReadOnly = true;
            this.dgvBatchResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBatchResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBatchResults.RowHeadersVisible = false;
            this.dgvBatchResults.BorderStyle = System.Windows.Forms.BorderStyle.None;

            // Sekme 3: Model Eğitimi
            this.tpTraining.Text = "Model Eğitimi";
            this.tpTraining.Padding = new System.Windows.Forms.Padding(10);
            this.tpTraining.Controls.Add(this.txtTrainingLog);
            this.tpTraining.Controls.Add(this.lblTrainingMetrics);
            this.tpTraining.Controls.Add(this.pnlTrainConfig);

            this.pnlTrainConfig.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTrainConfig.Size = new System.Drawing.Size(630, 95);
            this.pnlTrainConfig.Controls.Add(this.lblDatasetFolder);
            this.pnlTrainConfig.Controls.Add(this.txtDatasetPath);
            this.pnlTrainConfig.Controls.Add(this.btnBrowseDataset);
            this.pnlTrainConfig.Controls.Add(this.lblEpochs);
            this.pnlTrainConfig.Controls.Add(this.numEpochs);
            this.pnlTrainConfig.Controls.Add(this.btnStartTraining);

            this.lblDatasetFolder.Text = "Eğitim Veri Seti Klasörü (Alt klasörler kategori etiketi olur):";
            this.lblDatasetFolder.Location = new System.Drawing.Point(2, 6);
            this.lblDatasetFolder.AutoSize = true;

            this.txtDatasetPath.Location = new System.Drawing.Point(2, 28);
            this.txtDatasetPath.Width = 520;
            this.txtDatasetPath.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;

            this.btnBrowseDataset.Text = "Gözat...";
            this.btnBrowseDataset.IconGlyph = "";
            this.btnBrowseDataset.Variant = ImageClassifier.Forms.ButtonVariant.Secondary;
            this.btnBrowseDataset.Location = new System.Drawing.Point(526, 24);
            this.btnBrowseDataset.Size = new System.Drawing.Size(98, 30);
            this.btnBrowseDataset.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnBrowseDataset.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);

            this.lblEpochs.Text = "Epoch Sayısı:";
            this.lblEpochs.Location = new System.Drawing.Point(2, 64);
            this.lblEpochs.AutoSize = true;

            this.numEpochs.Location = new System.Drawing.Point(95, 61);
            this.numEpochs.Width = 70;
            this.numEpochs.Minimum = 10;
            this.numEpochs.Maximum = 100;
            this.numEpochs.Value = 30;

            this.btnStartTraining.Text = "Eğitimi Başlat (Transfer Learning)";
            this.btnStartTraining.IconGlyph = "";
            this.btnStartTraining.Variant = ImageClassifier.Forms.ButtonVariant.Primary;
            this.btnStartTraining.Location = new System.Drawing.Point(185, 57);
            this.btnStartTraining.Size = new System.Drawing.Size(280, 32);
            this.btnStartTraining.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblTrainingMetrics.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTrainingMetrics.Height = 28;
            this.lblTrainingMetrics.Text = "Eğitim metrikleri hazır bekliyor.";
            this.lblTrainingMetrics.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTrainingMetrics.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.txtTrainingLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTrainingLog.Multiline = true;
            this.txtTrainingLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTrainingLog.ReadOnly = true;
            this.txtTrainingLog.Font = new System.Drawing.Font("Consolas", 8.5F);

            // statusStrip
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblStatus,
                this.lblModelInfo,
                this.prgBatch,
                this.lblStudentInfo
            });

            this.lblStatus.Text = "Hazır";
            this.lblStatus.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblStatus.Padding = new System.Windows.Forms.Padding(4, 0, 8, 0);

            this.lblModelInfo.Text = "Model: Yükleniyor...";
            this.lblModelInfo.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblModelInfo.Padding = new System.Windows.Forms.Padding(4, 0, 8, 0);

            this.prgBatch.Size = new System.Drawing.Size(160, 16);
            this.prgBatch.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prgBatch.Visible = false;

            this.lblStudentInfo.Spring = true;
            this.lblStudentInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblStudentInfo.Text = "İsmail Özdemir - 250541109 | YMH 219 Nesne Tabanlı Programlama";

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.MinimumSize = new System.Drawing.Size(960, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH 219 - ML.NET Görüntü Sınıflandırma | İsmail Özdemir (250541109)";

            this.Controls.Add(this.pnlMainBody);
            this.Controls.Add(this.pnlTopBar);
            this.Controls.Add(this.statusStrip);

            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.pnlTopActions.ResumeLayout(false);
            this.pnlMainBody.ResumeLayout(false);
            this.pnlLeft.ResumeLayout(false);
            this.pnlPreviewFrame.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.pnlLeftButtons.ResumeLayout(false);
            this.tblLeftSubButtons.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlPredictionCard.ResumeLayout(false);
            this.pnlPredictionCard.PerformLayout();
            this.tabResults.ResumeLayout(false);
            this.tpConfidenceScores.ResumeLayout(false);
            this.tpBatchResults.ResumeLayout(false);
            this.pnlBatchToolbar.ResumeLayout(false);
            this.pnlBatchToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBatchResults)).EndInit();
            this.tpTraining.ResumeLayout(false);
            this.tpTraining.PerformLayout();
            this.pnlTrainConfig.ResumeLayout(false);
            this.pnlTrainConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numEpochs)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
