using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AfterApp.UI.Controls
{
    public enum ModernButtonIcon
    {
        None,
        Sparkle,
        Reset
    }

    public class ModernButton : Button
    {
        private bool _isHovered;
        private bool _isPressed;
        private int _cornerRadius = 10;
        private bool _useGradient = true;
        private Color _gradientStartColor = Color.FromArgb(99, 102, 241);
        private Color _gradientEndColor = Color.FromArgb(59, 130, 246);
        private Color _surfaceColor = Color.FromArgb(30, 41, 59);
        private Color _borderColor = Color.FromArgb(51, 65, 85);
        private ModernButtonIcon _icon = ModernButtonIcon.None;

        public ModernButton()
        {
            DoubleBuffered = true;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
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
        [DefaultValue(10)]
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
        [DefaultValue(true)]
        public bool UseGradient
        {
            get => _useGradient;
            set
            {
                _useGradient = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color GradientStartColor
        {
            get => _gradientStartColor;
            set
            {
                _gradientStartColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color GradientEndColor
        {
            get => _gradientEndColor;
            set
            {
                _gradientEndColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color SurfaceColor
        {
            get => _surfaceColor;
            set
            {
                _surfaceColor = value;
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
        [DefaultValue(ModernButtonIcon.None)]
        public ModernButtonIcon IconKind
        {
            get => _icon;
            set
            {
                _icon = value;
                Invalidate();
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _isHovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _isHovered = false;
            _isPressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isPressed = true;
                Invalidate();
            }

            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _isPressed = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Clear with parent background so anti-aliased corners look razor sharp
            Color parentBackground = Parent?.BackColor ?? Color.FromArgb(21, 30, 50);
            if (Parent is RoundedCardPanel card)
            {
                parentBackground = card.FillColor;
            }

            graphics.Clear(parentBackground);

            var buttonBounds = new RectangleF(1f, 1f, Width - 2.5f, Height - 2.5f);
            using GraphicsPath buttonPath = DrawingHelpers.CreateRoundedRectangle(buttonBounds, _cornerRadius);

            float brightnessDelta = _isPressed ? -18f : (_isHovered ? 16f : 0f);

            if (_useGradient)
            {
                Color start = DrawingHelpers.AdjustBrightness(_gradientStartColor, brightnessDelta);
                Color end = DrawingHelpers.AdjustBrightness(_gradientEndColor, brightnessDelta);
                using var gradientBrush = new LinearGradientBrush(
                    buttonBounds,
                    start,
                    end,
                    LinearGradientMode.Horizontal);
                graphics.FillPath(gradientBrush, buttonPath);

                // Subtle top inner sheen
                var sheenBounds = new RectangleF(2f, 1.5f, Width - 4f, Height * 0.45f);
                using GraphicsPath sheenPath = DrawingHelpers.CreateRoundedRectangle(sheenBounds, _cornerRadius);
                using var sheenBrush = new SolidBrush(Color.FromArgb(24, Color.White));
                graphics.FillPath(sheenBrush, sheenPath);
            }
            else
            {
                Color fill = DrawingHelpers.AdjustBrightness(_surfaceColor, brightnessDelta);
                using var surfaceBrush = new SolidBrush(fill);
                graphics.FillPath(surfaceBrush, buttonPath);

                Color stroke = _isHovered
                    ? DrawingHelpers.AdjustBrightness(_borderColor, 26f)
                    : _borderColor;
                using var borderPen = new Pen(stroke, 1f);
                graphics.DrawPath(borderPen, buttonPath);
            }

            DrawContent(graphics);
        }

        private void DrawContent(Graphics graphics)
        {
            Size textSize = TextRenderer.MeasureText(
                graphics,
                Text,
                Font,
                Size,
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

            int iconSpace = _icon == ModernButtonIcon.None ? 0 : 22;
            int totalWidth = iconSpace + textSize.Width;
            int startX = (Width - totalWidth) / 2;
            int centerY = Height / 2;

            if (_icon == ModernButtonIcon.Sparkle)
            {
                DrawSparkleIcon(graphics, startX + 7, centerY, ForeColor);
            }
            else if (_icon == ModernButtonIcon.Reset)
            {
                DrawResetIcon(graphics, startX + 7, centerY, ForeColor);
            }

            var textRect = new Rectangle(
                startX + iconSpace,
                0,
                textSize.Width + 4,
                Height);

            TextRenderer.DrawText(
                graphics,
                Text,
                Font,
                textRect,
                ForeColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
        }

        private static void DrawSparkleIcon(Graphics graphics, float centerX, float centerY, Color color)
        {
            const float outer = 7f;
            const float inner = 2.1f;

            PointF[] star =
            {
                new PointF(centerX, centerY - outer),
                new PointF(centerX + inner, centerY - inner),
                new PointF(centerX + outer, centerY),
                new PointF(centerX + inner, centerY + inner),
                new PointF(centerX, centerY + outer),
                new PointF(centerX - inner, centerY + inner),
                new PointF(centerX - outer, centerY),
                new PointF(centerX - inner, centerY - inner)
            };

            using var brush = new SolidBrush(color);
            graphics.FillPolygon(brush, star);
        }

        private static void DrawResetIcon(Graphics graphics, float centerX, float centerY, Color color)
        {
            const float radius = 5.5f;
            var arcRect = new RectangleF(centerX - radius, centerY - radius, radius * 2f, radius * 2f);

            using var pen = new Pen(color, 1.7f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            graphics.DrawArc(pen, arcRect, -45f, 285f);

            PointF[] arrow =
            {
                new PointF(centerX + radius - 1.5f, centerY - radius + 0.5f),
                new PointF(centerX + radius + 2.5f, centerY - 2f),
                new PointF(centerX + radius - 3.5f, centerY - 1.5f)
            };
            using var brush = new SolidBrush(color);
            graphics.FillPolygon(brush, arrow);
        }
    }
}
