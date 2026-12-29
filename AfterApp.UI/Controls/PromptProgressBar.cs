using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AfterApp.UI.Controls
{
    public class PromptProgressBar : Control
    {
        private int _maximum = 100;
        private int _value;
        private Color _trackColor = Color.FromArgb(30, 41, 59);
        private Color _fillColor = Color.FromArgb(99, 102, 241);

        public PromptProgressBar()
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
            Height = 4;
        }

        [Category("Behavior")]
        [DefaultValue(100)]
        public int Maximum
        {
            get => _maximum;
            set
            {
                _maximum = Math.Max(1, value);
                Invalidate();
            }
        }

        [Category("Behavior")]
        [DefaultValue(0)]
        public int Value
        {
            get => _value;
            set
            {
                _value = Math.Max(0, value);
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color TrackColor
        {
            get => _trackColor;
            set
            {
                _trackColor = value;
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

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            float radius = Height / 2f;
            var trackBounds = new RectangleF(0, 0, Width - 1f, Height - 1f);
            using GraphicsPath trackPath = DrawingHelpers.CreateRoundedRectangle(trackBounds, radius);
            using var trackBrush = new SolidBrush(_trackColor);
            graphics.FillPath(trackBrush, trackPath);

            if (_value <= 0)
            {
                return;
            }

            float ratio = Math.Min(1f, _value / (float)_maximum);
            float fillWidth = Math.Max(Height, (Width - 1f) * ratio);
            var fillBounds = new RectangleF(0, 0, fillWidth, Height - 1f);

            using GraphicsPath fillPath = DrawingHelpers.CreateRoundedRectangle(fillBounds, radius);
            using var fillBrush = new SolidBrush(_fillColor);
            graphics.FillPath(fillBrush, fillPath);
        }
    }
}
