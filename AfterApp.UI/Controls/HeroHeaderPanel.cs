using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AfterApp.UI.Controls
{
    public class HeroHeaderPanel : Panel
    {
        public HeroHeaderPanel()
        {
            DoubleBuffered = true;
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var fullBounds = new Rectangle(0, 0, Width, Height);
            using var backgroundBrush = new LinearGradientBrush(
                fullBounds,
                Color.FromArgb(11, 17, 32),
                Color.FromArgb(20, 32, 62),
                LinearGradientMode.Horizontal);
            graphics.FillRectangle(backgroundBrush, fullBounds);

            // Soft ambient indigo glow on the right side
            var glowBounds = new Rectangle(Width - 360, -110, 420, 280);
            using var glowPath = new GraphicsPath();
            glowPath.AddEllipse(glowBounds);
            using var glowBrush = new PathGradientBrush(glowPath)
            {
                CenterColor = Color.FromArgb(52, 99, 102, 241),
                SurroundColors = new[] { Color.FromArgb(0, 99, 102, 241) }
            };
            graphics.FillPath(glowBrush, glowPath);

            // Subtle secondary cyan ambient glow near top left
            var secondaryGlowBounds = new Rectangle(-90, -130, 340, 240);
            using var secondaryPath = new GraphicsPath();
            secondaryPath.AddEllipse(secondaryGlowBounds);
            using var secondaryBrush = new PathGradientBrush(secondaryPath)
            {
                CenterColor = Color.FromArgb(28, 56, 189, 248),
                SurroundColors = new[] { Color.FromArgb(0, 56, 189, 248) }
            };
            graphics.FillPath(secondaryBrush, secondaryPath);

            // Crisp gradient bottom hairline
            var lineBounds = new Rectangle(0, Height - 2, Width, 2);
            using var lineBrush = new LinearGradientBrush(
                lineBounds,
                Color.FromArgb(99, 102, 241),
                Color.FromArgb(56, 189, 248),
                LinearGradientMode.Horizontal);
            graphics.FillRectangle(lineBrush, lineBounds);
        }
    }
}
