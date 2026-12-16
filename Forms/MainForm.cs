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
        private DateTime _last;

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
            _engine.State = GameState.Menu;

            _engine.OnFlap += () => _sound.PlayFlap();
            _engine.OnScore += () => _sound.PlayScore();
            _engine.OnHit += () => _sound.PlayHit();

            _lblScore = new Label { ForeColor = Color.White, Font = new Font("Arial", 16, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            _lblLevel = new Label { ForeColor = Color.Yellow, Font = new Font("Arial", 14, FontStyle.Bold), Location = new Point(20, 60), AutoSize = true };
            _lblHigh = new Label { ForeColor = Color.LightGreen, Font = new Font("Arial", 12), Location = new Point(20, 95), AutoSize = true };
            Controls.AddRange(new Control[] { _lblScore, _lblLevel, _lblHigh });

            _timer = new Timer { Interval = 16 };
            _timer.Tick += OnTick;
            _last = DateTime.Now;
            _timer.Start();

            KeyDown += OnKeyDown;
            MouseClick += OnMouseClick;
        }
        private void OnMouseClick(object sender, MouseEventArgs e)
        {
            if (_engine.State == GameState.Menu)
                StartLevel(1);
            else if (_engine.State == GameState.GameOver)
                _engine.State = GameState.Menu;
            else
                _engine.Jump();
        }
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (_engine.State == GameState.Menu) StartLevel(1);
                else if (_engine.State == GameState.GameOver) _engine.State = GameState.Menu;
                else _engine.Jump();
            }
            else if (e.KeyCode == Keys.R)
            {
                _engine.State = GameState.Menu;
            }
            else if (e.KeyCode == Keys.P)
            {
                if (_engine.State == GameState.Playing) _engine.State = GameState.Paused;
                else if (_engine.State == GameState.Paused) _engine.State = GameState.Playing;
            }
            else if (e.KeyCode == Keys.D1) StartLevel(1);
            else if (e.KeyCode == Keys.D2 && _save.UnblockLevel >=2) StartLevel(2);
            else if (e.KeyCode == Keys.D3 && _save.UnblockLevel >= 3) StartLevel(3);
        }

        private void StartLevel(int level)
        {
            _engine.Level = level;
            _engine.ResetLevel();
            _sound.StartBgm();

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
            float dt = (float)(now - _last).TotalSeconds;
            _last = now;

            _engine.Update(dt, ClientSize.Width, ClientSize.Height);

            if (_engine.State == GameState.Playing)
            {
                if (_engine.Score >=10 && _save.UnblockLevel < 2)
                {
                    _save.UnblockLevel = 2;
                    _save.Save();
                }
                if (_engine.Score >=20 && _save.UnblockLevel < 3)
                {
                    _save.UnblockLevel = 3;
                    _save.Save();
                }
            }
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
                Color color = c.Type == BonusType.Shield ? Color.Cyan :
                    c.Type == BonusType.Small ? Color.Magenta : Color.Gold;
                using (var brush = new SolidBrush(color))
                {
                    g.FillEllipse(brush, c.X - c.Rarius, c.Y - c.Rarius, c.Rarius * 2, c.Rarius * 2);

                }
            }

            DrawBird(g);

            if (_engine.Level ==3 && _engine.State ==GameState.Playing)
            {
                using (var pen = new Pen(Color.FromArgb(80, Color.White), 2))
                {
                    for (int i = 0; i<6;  i++)
                    {
                        float y = (i * 100 + _engine.ParallaxOffset * 2) % ClientSize.Height;
                        g.DrawLine(pen, 0, y, ClientSize.Width, y);
                    }

                }

            }
            if (_engine.State == GameState.Menu) DrawMenu(g);
            else if (_engine.State == GameState.Paused) DrawPaused(g);
            else if (_engine.State == GameState.GameOver) DrawGameOver(g);
        }

        private void DrawMenu(Graphics g)
        {
            using (var brush = new SolidBrush(Color.FromArgb(180,0,0,0)))
                g.FillRectangle(brush,0,0,ClientSize.Width,ClientSize.Height);
            using (var font = new Font("Arial", 28, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.White))
                g.DrawString("FLAPPY BIRD", font, brush, 180, 120);

            using (var font = new Font("Arial", 16))
            using (var brush = new SolidBrush(Color.Yellow))
            {
                g.DrawString("Нажмите SPACE или кликните - начать день (Уровень 1)", font, brush, 150, 240);
                g.DrawString("1 / 2 / 3 - выбор открытого уровня", font, brush, 240, 280);
                g.DrawString("P - пауза, R - меню", font, brush, 280, 320);
            }

        }

        private void DrawPaused(Graphics g)
        {
            using (var brush = new SolidBrush(Color.FromArgb(150,0,0,0)))
                g.FillRectangle(brush,0,0,ClientSize.Width, ClientSize.Height);
            using (var font = new Font("Arial", 32, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.White))
                g.DrawString("ПАУЗА", font, brush, 320, 260);
        }

        private void DrawGameOver(Graphics g)
        {
            using (var brush = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
                g.FillRectangle(brush, 0, 0, ClientSize.Width, ClientSize.Height);

            using (var font = new Font("Arial", 32, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.Red))
                g.DrawString("GAME OVER", font, brush, 280, 200);

            using (var font = new Font("Arial", 18))
            using (var brush = new SolidBrush(Color.White))
                g.DrawString($"Счет: {_engine.Score}\nНажмите SPACE - меню", font, brush, 290, 280);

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

            float o2 = _engine.ParallaxOffset * 0.35f % 220;
            using (var brush = new SolidBrush(Color.FromArgb(90, Color.SteelBlue)))
            {
                for (int i = -1; i < 6; i++)
                {
                    g.FillPolygon(brush, new[]
                    {
                    new Point(i*220-(int)o2,ClientSize.Height),
                    new Point(i*220+110 - (int)o2,ClientSize.Height-180),
                    new Point(i*220+220-(int)o2,ClientSize.Height)
                });
                }
            }

            float o3 = _engine.ParallaxOffset * 0.6f % 150;
            using (var brush = new SolidBrush(Color.FromArgb(120, Color.SeaGreen)))
            {
                for (int i = -1; i < 8; i++)
                {
                    g.FillPolygon(brush, new[]
                    {
                    new Point(i*150-(int)o3,ClientSize.Height),
                    new Point(i*150+75 - (int)o3,ClientSize.Height-100),
                    new Point(i*150+150-(int)o3,ClientSize.Height)
                });
                }
            }

        }

        private void DrawBird(Graphics g)
        {
            var state = g.Save();
            g.TranslateTransform(_engine.Player.X, _engine.Player.Y);
            g.RotateTransform(_engine.Player.Angle);

            float r = _engine.Player.Radius;

            using (var body = new SolidBrush(Color.Yellow))
            {
                g.FillEllipse(body,-r,-r,r*2,r*2);

            }

            using (var wing = new SolidBrush(Color.Orange))
            {
                float wingY = _engine.Player.WingPhase == 1 ? -r * 0.4f : r * 0.1f;
                g.FillEllipse(wing, -r*0.8f, wingY, r * 1.1f, r * 0.5f);

            }

            using (var eye = new SolidBrush(Color.Black))
            {
                g.FillEllipse(eye, r*0.2f, -r * 0.6f, r*0.4f, r * 0.4f);

            }

            using (var beak = new SolidBrush(Color.Orange))
            {
                g.FillPolygon(beak, new[] {
                    new Point((int)(r*0.9f),(int)(-r*0.15f)),
                    new Point((int)(r*1.6f),(int)(r*0.1f)),
                    new Point((int)(r*0.9f),(int)(r*0.35f))
                    });
            }

            if (_engine.Player.HasShied)
            {
                using (var pen = new Pen(Color.Cyan, 3))
                {
                    g.DrawEllipse(pen, -r - 4, -r - 4, r * 2 + 8, r * 2 + 8);
                }
            }
            g.Restore(state);
        }
        
    }
}
