using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AfterApp.UI.Controls
{
    public class PillBadgeLabel : Control
    {
        private Color _fillColor = Color.FromArgb(30, 41, 59);
        private Color _borderColor = Color.FromArgb(51, 65, 85);
        private Color _dotColor = Color.Empty;
        private bool _showDot;

        public PillBadgeLabel()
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
            Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            ForeColor = Color.FromArgb(148, 163, 184);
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
        public Color DotColor
        {
            get => _dotColor;
            set
            {
                _dotColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DefaultValue(false)]
        public bool ShowDot
        {
            get => _showDot;
            set
            {
                _showDot = value;
                Invalidate();
            }
        }

        protected override void OnTextChanged(System.EventArgs e)
        {
            Invalidate();
            base.OnTextChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using GraphicsPath path = DrawingHelpers.CreateRoundedRectangle(bounds, bounds.Height / 2f);
            using var fillBrush = new SolidBrush(_fillColor);
            graphics.FillPath(fillBrush, path);

            if (!_borderColor.IsEmpty)
            {
                using var borderPen = new Pen(_borderColor, 1f);
                graphics.DrawPath(borderPen, path);
            }

            int dotOffset = 0;
            if (_showDot && !_dotColor.IsEmpty)
            {
                dotOffset = 11;
                using var dotBrush = new SolidBrush(_dotColor);
                float dotY = (Height - 6f) / 2f;
                graphics.FillEllipse(dotBrush, 11f, dotY, 6f, 6f);
            }

            var textBounds = new Rectangle(dotOffset, 0, Width - dotOffset, Height);
            TextRenderer.DrawText(
                graphics,
                Text,
                Font,
                textBounds,
                ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }
    }
}
