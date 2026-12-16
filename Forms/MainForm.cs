using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Flappy_Bird.Core;
using Flappy_Bird.Models;

namespace Flappy_Bird.Forms
{
    /// <summary>
    /// Главная форма игры.
    /// </summary>
    public class MainForm : Form
    {
        private GameEngine _engine;
        private SoundManager _sound;
        private GameSaveData _save;
        private Timer _timer;
        private DateTime _lastTime;

        private Label _lblScore;
        private Label _lblLevel;
        private Label _lblHigh;

        /// <summary>
        /// Конструктор формы.
        /// </summary>
        public MainForm()
        {
            Text = "Flappy Bird";
            Size = new Size(800, 600);
            DoubleBuffered = true;
            BackColor = Color.SkyBlue;
            KeyPreview = true;
            StartPosition = FormStartPosition.CenterScreen;

            _save = GameSaveData.Load();
            _sound = new SoundManager { Volume = _save.Volume };
            _engine = new GameEngine(_save);

            _engine.OnFlap += () => _sound.PlayFlap();
            _engine.OnScore += () => _sound.PlayScore();
            _engine.OnHit += () => _sound.PlayHit();

            _lblScore = new Label { ForeColor = Color.White, Font = new Font("Arial", 16, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            _lblLevel = new Label { ForeColor = Color.Yellow, Font = new Font("Arial", 14, FontStyle.Bold), Location = new Point(20, 60), AutoSize = true };
            _lblHigh = new Label { ForeColor = Color.LightGreen, Font = new Font("Arial", 12), Location = new Point(20, 95), AutoSize = true };
            Controls.AddRange(new Control[] { _lblScore, _lblLevel, _lblHigh });

            _timer = new Timer { Interval = 16 };
            _timer.Tick += OnTick;
            _lastTime = DateTime.Now;
            _timer.Start();

            KeyDown += OnKeyDown;
            MouseClick += (s, e) => _engine.Jump();
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
                _engine.Jump();
            else if (e.KeyCode == Keys.R)
                _engine.ResetGame();
            else if (e.KeyCode == Keys.D1)
                SetLevel(1);
            else if (e.KeyCode == Keys.D2)
                SetLevel(2);
            else if (e.KeyCode == Keys.D3)
                SetLevel(3);
        }

        private void SetLevel(int level)
        {
            _engine.Level = level;
            _engine.ResetGame();

            if (level == 1)
                BackColor = Color.SkyBlue;
            else if (level == 2)
                BackColor = Color.Orange;
            else
                BackColor = Color.MidnightBlue;
        }

        private void OnTick(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            float dt = (float)(now - _lastTime).TotalSeconds;
            _lastTime = now;

            _engine.Update(dt, ClientSize.Width, ClientSize.Height);
            UpdateLabels();
            Invalidate();
        }

        private void UpdateLabels()
        {
            _lblScore.Text = $"Счет: {_engine.Score}";
            _lblLevel.Text = $"Уровень: {_engine.Level}";
            _lblHigh.Text = $"Рекорд: {_save.HighScore}";
        }

        /// <summary>
        /// Отрисовка.
        /// </summary>
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawParallax(g);

            foreach (var pipe in _engine.Pipes)
            {
                using (var brush = new SolidBrush(Color.ForestGreen))
                {
                    g.FillRectangle(brush, pipe.X, 0, pipe.Width, pipe.GapY);
                    g.FillRectangle(brush, pipe.X, pipe.GapY + pipe.GapHeight, pipe.Width, ClientSize.Height);
                }
                
            }

            foreach (var c in _engine.Coins)
            {
                using (var brush = new SolidBrush(c.IsShied ? Color.Cyan : Color.Gold))
                {
                    g.FillEllipse(brush, c.X - c.Rarius, c.Y - c.Rarius, c.Rarius * 2, c.Rarius * 2);

                }
            }

            DrawBird(g);

            if (_engine.IsGameOver)
            {
                using (var brush = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
                {
                    g.FillRectangle(brush, 0, 0, ClientSize.Width, ClientSize.Height);

                }

                using (var font = new Font("Arial", 28, FontStyle.Bold))
                using (var textBrush = new SolidBrush(Color.Red))
                {
                    g.DrawString("GAME OWER\nНажмите R", font, textBrush, 250, 250);
                }
            }
        }

        private void DrawParallax(Graphics g)
        {
            float o1 = _engine.ParallaxOffset * 0.2f % 200;
            for (int i = -1; i < 6; i++)
            {
                using (var brush = new SolidBrush(Color.FromArgb(100, Color.LightCyan)))
                {
                    g.FillEllipse(brush, i * 200 - o1, 80, 150, 60);

                }
            }

            float o2 = _engine.ParallaxOffset * 0.5f % 150;
            using (var b = new SolidBrush(Color.FromArgb(80, Color.SeaGreen)))
            {
                for (int i = -1; i < 8; i++)
                {
                    g.FillPolygon(b, new[]
                    {
                    new Point(i*150-(int)o2,ClientSize.Height),
                    new Point(i*150+75 - (int)o2,ClientSize.Height-150),
                    new Point(i*150+150-(int)o2,ClientSize.Height)
                });
                }
            }
                
        }

        private void DrawBird(Graphics g)
        {
            var state = g.Save();
            g.TranslateTransform(_engine.Player.X, _engine.Player.Y);
            g.RotateTransform(_engine.Player.Angle);

            using (var body = new SolidBrush(Color.Yellow))
            {
                g.FillEllipse(body, -_engine.Player.Radius, -_engine.Player.Radius, -_engine.Player.Radius * 2, -_engine.Player.Radius * 2);

            }

            using (var eye = new SolidBrush(Color.Black))
            {
                g.FillEllipse(eye, 4, -8, 6, 6);

            }

            using (var beak = new SolidBrush(Color.Orange))
            {
                g.FillPolygon(beak, new[] { new Point(14, -2), new Point(26, 2), new Point(14, 6) });
            }

            g.Restore(state);
        }
        
    }
}
