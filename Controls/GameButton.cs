using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Flappy_Bird.Controls
{
    /// <summary>
    /// Кастомная кнопка в игровом стиле (градиент, скругление, тень).
    /// </summary>
    public class GameButton : Button
    {
        /// <summary>Основной цвет.</summary>
        public Color BaseColor { get; set; } = Color.FromArgb(60, 180, 75);

        /// <summary>Радиус скругления.</summary>
        public int CornerRadius { get; set; } = 14;

        private bool _hover;

        /// <summary>Конструктор кнопки.</summary>
        public GameButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 13, FontStyle.Bold);
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            MouseEnter += (s, e) => { _hover = true; Invalidate(); };
            MouseLeave += (s, e) => { _hover = false; Invalidate(); };
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            var g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(2, 2, Width - 4, Height - 4);

            using (var path = RoundedRect(rect, CornerRadius))
            {
                using (var shadow = new SolidBrush(Color.FromArgb(70, 0, 0, 0)))
                {
                    var shadowRect = rect;
                    shadowRect.Offset(2, 3);
                    using (var shadowPath = RoundedRect(shadowRect, CornerRadius))
                        g.FillPath(shadow, shadowPath);
                }

                Color top = _hover ? ControlPaint.Light(BaseColor, 0.25f) : ControlPaint.Light(BaseColor, 0.1f);
                Color bottom = _hover ? BaseColor : ControlPaint.Dark(BaseColor, 0.15f);

                using (var brush = new LinearGradientBrush(rect, top, bottom, 90f))
                    g.FillPath(brush, path);

                using (var pen = new Pen(Color.FromArgb(120, Color.White), 2))
                    g.DrawPath(pen, path);
            }

            var textSize = g.MeasureString(Text, Font);
            float tx = (Width - textSize.Width) / 2f;
            float ty = (Height - textSize.Height) / 2f;

            using (var shadow = new SolidBrush(Color.FromArgb(140, Color.Black)))
                g.DrawString(Text, Font, shadow, tx + 1, ty + 2);

            using (var brush = new SolidBrush(ForeColor))
                g.DrawString(Text, Font, brush, tx, ty);
        }

        private static GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}