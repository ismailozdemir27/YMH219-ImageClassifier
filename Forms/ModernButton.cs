using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace ImageClassifier.Forms
{
    /// <summary>
    /// Buton görünüm türleri: Birincil (dolu vurgu rengi), İkincil (kenarlıklı) ve Tehlike (silme vb.).
    /// </summary>
    public enum ButtonVariant
    {
        Primary,
        Secondary,
        Danger
    }

    /// <summary>
    /// Yuvarlatılmış köşeli, düz (flat) tasarımlı, üzerine gelme / basılma / pasif durum renklerine
    /// ve isteğe bağlı Segoe MDL2 ikonuna sahip modern buton.
    /// </summary>
    [DesignerCategory("Code")]
    public class ModernButton : Button
    {
        private bool _isHovered;
        private bool _isPressed;
        private int _cornerRadius = 8;
        private string _iconGlyph = string.Empty;
        private ButtonVariant _variant = ButtonVariant.Secondary;

        private Color _normalBack = Color.White;
        private Color _hoverBack = Color.FromArgb(241, 245, 249);
        private Color _pressedBack = Color.FromArgb(226, 232, 240);
        private Color _borderColor = Color.FromArgb(226, 232, 240);
        private Color _textColor = Color.FromArgb(15, 23, 42);
        private Color _disabledBack = Color.FromArgb(241, 245, 249);
        private Color _disabledText = Color.FromArgb(148, 163, 184);

        private static readonly string IconFontName = ResolveIconFontName();

        public ModernButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint |
                     ControlStyles.SupportsTransparentBackColor, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Margin = new Padding(4);
            Padding = new Padding(10, 0, 10, 0);
            UseVisualStyleBackColor = false;
        }

        [Category("Görünüm")]
        [DefaultValue(8)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = Math.Max(0, value); Invalidate(); }
        }

        /// <summary>Segoe MDL2 Assets / Segoe Fluent Icons karakteri (ör. "").</summary>
        [Category("Görünüm")]
        [DefaultValue("")]
        public string IconGlyph
        {
            get => _iconGlyph;
            set { _iconGlyph = value ?? string.Empty; Invalidate(); }
        }

        [Category("Görünüm")]
        [DefaultValue(ButtonVariant.Secondary)]
        public ButtonVariant Variant
        {
            get => _variant;
            set { _variant = value; Invalidate(); }
        }

        /// <summary>
        /// Tema değiştiğinde buton renklerini topluca ayarlar.
        /// </summary>
        public void SetPalette(Color normal, Color hover, Color pressed, Color text, Color border, Color disabledBack, Color disabledText)
        {
            _normalBack = normal;
            _hoverBack = hover;
            _pressedBack = pressed;
            _textColor = text;
            _borderColor = border;
            _disabledBack = disabledBack;
            _disabledText = disabledText;
            BackColor = normal;
            ForeColor = text;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { _isHovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _isHovered = false; _isPressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs mevent) { if (mevent.Button == MouseButtons.Left) { _isPressed = true; Invalidate(); } base.OnMouseDown(mevent); }
        protected override void OnMouseUp(MouseEventArgs mevent) { _isPressed = false; Invalidate(); base.OnMouseUp(mevent); }
        protected override void OnEnabledChanged(EventArgs e) { Cursor = Enabled ? Cursors.Hand : Cursors.Default; Invalidate(); base.OnEnabledChanged(e); }
        protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
        protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            // Köşelerin arkasını ebeveyn arka planıyla doldur
            Color parentBack = Parent?.BackColor ?? SystemColors.Control;
            using (var parentBrush = new SolidBrush(parentBack))
            {
                g.FillRectangle(parentBrush, ClientRectangle);
            }

            Color back;
            Color text;
            if (!Enabled)
            {
                back = _disabledBack;
                text = _disabledText;
            }
            else if (_isPressed)
            {
                back = _pressedBack;
                text = _textColor;
            }
            else if (_isHovered)
            {
                back = _hoverBack;
                text = _textColor;
            }
            else
            {
                back = _normalBack;
                text = _textColor;
            }

            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (GraphicsPath path = CreateRoundedPath(rect, _cornerRadius))
            {
                using (var backBrush = new SolidBrush(back))
                {
                    g.FillPath(backBrush, path);
                }

                bool drawBorder = _variant != ButtonVariant.Primary || !Enabled;
                if (drawBorder)
                {
                    Color border = Enabled ? _borderColor : ControlPaint.Light(_disabledText, 0.6f);
                    using var pen = new Pen(border, 1f);
                    g.DrawPath(pen, path);
                }

                if (Focused && ShowFocusCues && Enabled)
                {
                    var focusRect = RectangleF.Inflate(rect, -3f, -3f);
                    using GraphicsPath focusPath = CreateRoundedPath(focusRect, Math.Max(0, _cornerRadius - 3));
                    using var focusPen = new Pen(Color.FromArgb(140, text), 1f) { DashStyle = DashStyle.Dot };
                    g.DrawPath(focusPen, focusPath);
                }
            }

            DrawContent(g, text);
        }

        private void DrawContent(Graphics g, Color textColor)
        {
            const TextFormatFlags flags = TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter |
                                          TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding;

            bool hasIcon = !string.IsNullOrEmpty(_iconGlyph) && IconFontName.Length > 0;
            bool hasText = !string.IsNullOrEmpty(Text);

            using Font iconFont = new Font(IconFontName.Length > 0 ? IconFontName : "Segoe UI", Font.Size + 1.5f, FontStyle.Regular);

            // Ölçüm EndEllipsis olmadan yapılmalı; aksi halde boş boyutla metin kısaltılmış ölçülür
            const TextFormatFlags measureFlags = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            Size textSize = hasText ? TextRenderer.MeasureText(g, Text, Font, Size.Empty, measureFlags) : Size.Empty;
            Size iconSize = hasIcon ? TextRenderer.MeasureText(g, _iconGlyph, iconFont, Size.Empty, measureFlags) : Size.Empty;
            int gap = hasIcon && hasText ? 8 : 0;

            int available = Math.Max(0, Width - Padding.Horizontal);
            int contentWidth = Math.Min(available, iconSize.Width + gap + textSize.Width);
            int x = Padding.Left + Math.Max(0, (available - contentWidth) / 2);

            if (hasIcon)
            {
                var iconRect = new Rectangle(x, 0, iconSize.Width, Height);
                TextRenderer.DrawText(g, _iconGlyph, iconFont, iconRect, textColor, flags);
                x += iconSize.Width + gap;
            }

            if (hasText)
            {
                var textRect = new Rectangle(x, 0, Math.Max(0, Padding.Left + available - x), Height);
                TextRenderer.DrawText(g, Text, Font, textRect, textColor, flags);
            }
        }

        private static GraphicsPath CreateRoundedPath(RectangleF rect, int radius)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
            if (d <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static string ResolveIconFontName()
        {
            try
            {
                using var installed = new InstalledFontCollection();
                foreach (string candidate in new[] { "Segoe Fluent Icons", "Segoe MDL2 Assets" })
                {
                    foreach (FontFamily family in installed.Families)
                    {
                        if (family.Name.Equals(candidate, StringComparison.OrdinalIgnoreCase))
                        {
                            return candidate;
                        }
                    }
                }
            }
            catch
            {
                // İkon fontu bulunamazsa yalnızca metin çizilir.
            }
            return string.Empty;
        }
    }
}
