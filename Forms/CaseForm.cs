using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Flappy_Bird.Core;
using Flappy_Bird.Models;

namespace Flappy_Bird.Forms
{
    /// <summary>Анимированное открытие кейса (рулетка скинов).</summary>
    public partial class CaseForm : Form
    { 
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private readonly GameSaveData _save;
        private readonly AssetManager _assets;
        private readonly int _resultSkin;

        private readonly List<int> _strip = new List<int>();
        private readonly Timer _timer;
        private DateTime _startTime;
        private readonly float _duration = 4.2f;
        private bool _finished;

        private const int CenterIndex = 35;
        private const int ItemW = 150;
        private const int ItemH = 180;

        private readonly Font _fontTitle = new Font("Segoe UI Semibold", 28, FontStyle.Bold);
        private readonly Font _fontName = new Font("Segoe UI Semibold", 18, FontStyle.Bold);
        private readonly Font _fontSmall = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
        private readonly Font _fontHint = new Font("Segoe UI Semibold", 11);

        /// <summary>Конструктор анимации кейса.</summary>
        public CaseForm(GameSaveData save, AssetManager assets, int resultSkin)
        {
            _save = save;
            _assets = assets;
            _resultSkin = resultSkin;

            Text = "Открытие кейса";
            ClientSize = new Size(900, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(10, 12, 24);

            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);

            BuildStrip();

            _timer = new Timer { Interval = 16 };
            _timer.Tick += OnTick;
            _startTime = DateTime.Now;
            _timer.Start();

            MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && e.Y < 40)
                {
                    ReleaseCapture();
                    SendMessage(Handle, 0xA1, 0x2, 0);
                }
            };
        }

        private void BuildStrip()
        {
            var rnd = new Random();
            for (int i = 0; i < 45; i++)
                _strip.Add(rnd.Next(0, _assets.SkinCount));

            _strip[CenterIndex] = _resultSkin;
        }

        private void OnTick(object sender, EventArgs e)
        {
            var elapsed = (float)(DateTime.Now - _startTime).TotalSeconds;
            if (elapsed >= _duration)
            {
                _timer.Stop();
                _finished = true;
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            DrawBackground(g);

            float elapsed = (float)(DateTime.Now - _startTime).TotalSeconds;
            float t = Math.Min(1f, elapsed / _duration);
            float ease = 1f - (float)Math.Pow(1f - t, 3.5);
            float targetScroll = CenterIndex * ItemW;
            float scroll = ease * targetScroll;

            DrawRoulette(g, scroll, _finished);

            if (!_finished)
                DrawHeader(g, "ОТКРЫТИЕ КЕЙСА...");
            else
            {
                DrawHeader(g, "ПОЗДРАВЛЯЕМ!");
                DrawResult(g);
            }

            // Крестик
            using (var pen = new Pen(Color.White, 3))
            {
                g.DrawLine(pen, ClientSize.Width - 30, 15, ClientSize.Width - 15, 30);
                g.DrawLine(pen, ClientSize.Width - 15, 15, ClientSize.Width - 30, 30);
            }
        }

        private void DrawBackground(Graphics g)
        {
            using (var bg = new LinearGradientBrush(
                new Rectangle(0, 0, ClientSize.Width, ClientSize.Height),
                Color.FromArgb(35, 20, 70),
                Color.FromArgb(5, 5, 15),
                90f))
            {
                g.FillRectangle(bg, 0, 0, ClientSize.Width, ClientSize.Height);
            }

            using (var ray = new Pen(Color.FromArgb(20, Color.White), 2))
            {
                int cx = ClientSize.Width / 2;
                int cy = 260;
                for (int i = 0; i < 24; i++)
                {
                    double angle = i * Math.PI / 12;
                    int x2 = cx + (int)(Math.Cos(angle) * 700);
                    int y2 = cy + (int)(Math.Sin(angle) * 700);
                    g.DrawLine(ray, cx, cy, x2, y2);
                }
            }
        }

        private void DrawHeader(Graphics g, string title)
        {
            var size = g.MeasureString(title, _fontTitle);
            float x = (ClientSize.Width - size.Width) / 2f;

            using (var shadow = new SolidBrush(Color.FromArgb(160, Color.Black)))
                g.DrawString(title, _fontTitle, shadow, x + 3, 33);

            using (var brush = new LinearGradientBrush(
                new Rectangle((int)x, 30, (int)size.Width, (int)size.Height),
                Color.FromArgb(255, 240, 120), Color.FromArgb(255, 150, 30), 90f))
            {
                g.DrawString(title, _fontTitle, brush, x, 30);
            }
        }

        private void DrawRoulette(Graphics g, float scroll, bool finished)
        {
            int centerX = ClientSize.Width / 2;
            int centerY = 260;

            using (var highlight = new SolidBrush(Color.FromArgb(30, Color.Gold)))
                g.FillRectangle(highlight, centerX - ItemW / 2, centerY - ItemH / 2 - 10, ItemW, ItemH + 20);

            int firstIndex = (int)Math.Floor((scroll - centerX) / ItemW) - 1;
            int lastIndex = (int)Math.Ceiling((scroll + centerX) / ItemW) + 1;

            for (int i = Math.Max(0, firstIndex); i <= Math.Min(_strip.Count - 1, lastIndex); i++)
            {
                float x = centerX + (i * ItemW - scroll) - ItemW / 2;
                float y = centerY - ItemH / 2;

                bool isCenter = finished
                    ? Math.Abs((x + (ItemW - 12) / 2f) - centerX) < 20
                    : Math.Abs((x + (ItemW - 12) / 2f) - centerX) < ItemW / 2f;

                DrawCard(g, new RectangleF(x, y, ItemW - 12, ItemH), _strip[i], isCenter);
            }

            int topY = centerY - ItemH / 2 - 20;
            int bottomY = centerY + ItemH / 2 + 10;

            g.FillPolygon(Brushes.Gold, new[]
            {
                new Point(centerX - 14, topY),
                new Point(centerX + 14, topY),
                new Point(centerX, topY + 18)
            });
            g.FillPolygon(Brushes.Gold, new[]
            {
                new Point(centerX - 14, bottomY),
                new Point(centerX + 14, bottomY),
                new Point(centerX, bottomY - 18)
            });
        }

        private void DrawCard(Graphics g, RectangleF rect, int skinIndex, bool center)
        {
            bool limited = skinIndex >= 10;

            using (var cell = new LinearGradientBrush(rect,
                center ? Color.FromArgb(90, 70, 140) : Color.FromArgb(45, 50, 70),
                Color.FromArgb(25, 28, 40), 90f))
            {
                g.FillRectangle(cell, rect);
            }

            using (var border = new Pen(
                center ? Color.Gold : (limited ? Color.MediumOrchid : Color.FromArgb(70, 80, 100)),
                center ? 3 : 1))
            {
                g.DrawRectangle(border, rect.X, rect.Y, rect.Width, rect.Height);
            }

            var img = _assets.GenerateBirdForSkin(skinIndex, 0);
            if (img != null)
                g.DrawImage(img, rect.X + 18, rect.Y + 16, rect.Width - 36, rect.Height - 70);

            string name = _assets.GetSkinName(skinIndex);
            var size = g.MeasureString(name, _fontSmall);
            using (var brush = new SolidBrush(limited ? Color.Gold : Color.White))
                g.DrawString(name, _fontSmall, brush, rect.X + (rect.Width - size.Width) / 2f, rect.Bottom - 40);
        }

        private void DrawResult(Graphics g)
        {
            string name = _assets.GetSkinName(_resultSkin);
            bool limited = _resultSkin >= 10;
            string text = (limited ? "✨ " : "") + name;

            var size = g.MeasureString(text, _fontName);
            float x = (ClientSize.Width - size.Width) / 2f;
            float y = 400;

            if (limited)
            {
                using (var glow = new SolidBrush(Color.FromArgb(80, Color.Gold)))
                    g.FillEllipse(glow, x - 20, y - 10, size.Width + 40, size.Height + 20);
            }

            using (var brush = new SolidBrush(limited ? Color.Gold : Color.White))
                g.DrawString(text, _fontName, brush, x, y);

            using (var hint = new SolidBrush(Color.FromArgb(180, Color.White)))
                g.DrawString("Нажмите, чтобы закрыть", _fontHint, hint, 360, 460);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.X > ClientSize.Width - 35 && e.Y < 35) { Close(); return; }
            if (_finished) Close();
        }
    }
}