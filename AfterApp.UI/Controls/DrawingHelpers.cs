using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace AfterApp.UI.Controls
{
    internal static class DrawingHelpers
    {
        public static GraphicsPath CreateRoundedRectangle(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            float clampedRadius = Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2f);

            if (clampedRadius <= 0.1f)
            {
                path.AddRectangle(bounds);
                return path;
            }

            float diameter = clampedRadius * 2f;

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            return path;
        }

        public static Color AdjustBrightness(Color color, float delta)
        {
            int red = ClampColorChannel((int)(color.R + delta));
            int green = ClampColorChannel((int)(color.G + delta));
            int blue = ClampColorChannel((int)(color.B + delta));
            return Color.FromArgb(color.A, red, green, blue);
        }

        private static int ClampColorChannel(int value)
        {
            if (value < 0)
            {
                return 0;
            }

            if (value > 255)
            {
                return 255;
            }

            return value;
        }
    }
}
