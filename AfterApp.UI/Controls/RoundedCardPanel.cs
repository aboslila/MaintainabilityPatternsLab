using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AfterApp.UI.Controls
{
    public class RoundedCardPanel : Panel
    {
        private int _cornerRadius = 14;
        private int _borderThickness = 1;
        private Color _fillColor = Color.FromArgb(21, 30, 50);
        private Color _borderColor = Color.FromArgb(38, 51, 77);
        private Color _accentColor = Color.Empty;
        private bool _showLeftAccent;

        public RoundedCardPanel()
        {
            DoubleBuffered = true;
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
        }

        [Category("Appearance")]
        [DefaultValue(14)]
        public int CornerRadius
        {
            get => _cornerRadius;
            set
            {
                _cornerRadius = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DefaultValue(1)]
        public int BorderThickness
        {
            get => _borderThickness;
            set
            {
                _borderThickness = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color FillColor
        {
            get => _fillColor;
            set
            {
                _fillColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor
        {
            get => _borderColor;
            set
            {
                _borderColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color AccentColor
        {
            get => _accentColor;
            set
            {
                _accentColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DefaultValue(false)]
        public bool ShowLeftAccent
        {
            get => _showLeftAccent;
            set
            {
                _showLeftAccent = value;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float halfBorder = _borderThickness / 2f;
            var cardBounds = new RectangleF(
                halfBorder,
                halfBorder,
                Width - _borderThickness - 1f,
                Height - _borderThickness - 1f);

            using GraphicsPath cardPath = DrawingHelpers.CreateRoundedRectangle(cardBounds, _cornerRadius);
            using var fillBrush = new SolidBrush(_fillColor);
            graphics.FillPath(fillBrush, cardPath);

            if (_showLeftAccent && !_accentColor.IsEmpty)
            {
                Region previousClip = graphics.Clip;
                graphics.SetClip(cardPath);

                using var accentBrush = new SolidBrush(_accentColor);
                graphics.FillRectangle(accentBrush, 0, 0, 5, Height);

                graphics.Clip = previousClip;
            }

            if (_borderThickness > 0 && !_borderColor.IsEmpty)
            {
                using var borderPen = new Pen(_borderColor, _borderThickness);
                graphics.DrawPath(borderPen, cardPath);
            }
        }
    }
}
