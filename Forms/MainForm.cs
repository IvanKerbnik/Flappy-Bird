using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO.Pipelines;
using System.Runtime.InteropServices.WindowsRuntime;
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
        private readonly AssetManager _assets;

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
            _engine.OnNewHighScore += () => _sound.PlayScore();

            _lblScore = new Label { ForeColor = Color.White, Font = new Font("Arial", 16, FontStyle.Bold), Location = new Point(20, 20), AutoSize = true };
            _lblLevel = new Label { ForeColor = Color.Yellow, Font = new Font("Arial", 14, FontStyle.Bold), Location = new Point(20, 60), AutoSize = true };
            _lblHigh = new Label { ForeColor = Color.LightGreen, Font = new Font("Arial", 12), Location = new Point(20, 95), AutoSize = true };
            Controls.AddRange(new Control[] { _lblScore, _lblLevel, _lblHigh });

            _timer = new Timer { Interval = 16 };
            _timer.Tick += OnTick;
            _last = DateTime.Now;
            _timer.Start();

            _assets = new AssetManager();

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
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            DrawParallax(g);
            DrawBackground(g);

            // трубы с текстурами
            foreach (var pipe in _engine.Pipes)
            {
                var body = _assets.Get("pipe_body.png");
                var cap = _assets.Get("pipe_cap.png");
                if (body != null)
                {
                    g.DrawImage(body, pipe.X, 0, pipe.Width, pipe.GapY);
                    g.DrawImage(cap, pipe.X-5, pipe.GapY-26, pipe.Width+10,26);

                    g.DrawImage(body, pipe.X, pipe.GapY+pipe.GapHeight, pipe.Width, ClientSize.Height-(pipe.GapY+pipe.GapHeight));
                    g.DrawImage(body, pipe.X-5, pipe.GapY+pipe.GapHeight, pipe.Width+10, 26);
                }
                else
                {
                    using (var brush = new SolidBrush(Color.ForestGreen))
                    {
                        g.FillRectangle(brush, pipe.X, 0, pipe.Width, pipe.GapY);
                        g.FillRectangle(brush, pipe.X, pipe.GapY + pipe.GapHeight, pipe.Width, ClientSize.Height);
                    }
                }
                
                
            }

            // монеты/бонусы с текстурами
            foreach (var c in _engine.Coins)
            {
                
                string tex = c.Type == BonusType.Shield ? "shield.png" :
                    c.Type == BonusType.Small ? "small.png" : "coin.png";
                var img = _assets.Get(tex);
                if (img!=null)
                    g.DrawImage(img,c.X-c.Rarius,c.Y-c.Rarius,c.Rarius*2,c.Rarius*2);
            }

            DrawBird(g);

            if (_engine.State == GameState.Menu) DrawMenu(g);
            else if (_engine.State == GameState.Paused) DrawPaused(g);
            else if (_engine.State == GameState.GameOver) DrawGameOver(g);
        }

        private void DrawBackground(Graphics g)
        {
            // градиент фона под уровень
            Color top, bottom;
            if (_engine.Level == 1)
            {
                top = Color.FromArgb(135, 206, 250);
                bottom = Color.FromArgb(176, 224, 230);
            }
            else if (_engine.Level == 2)
            {
                top = Color.FromArgb(255, 140, 60);
                bottom = Color.FromArgb(255, 220, 150);
            }
            else
            {
                top = Color.FromArgb(10, 15, 40);
                bottom = Color.FromArgb(40, 50, 90);
            }

            using (var brush = new LinearGradientBrush(
                new Rectangle(0,0,ClientSize.Width,ClientSize.Height),top,bottom,90f))
            {
                g.FillRectangle(brush,0,0,ClientSize.Width, ClientSize.Height);
            }

            // солнце или луна
            if (_engine.Level == 1)
            {
                var sun = _assets.Get("sun.png");
                if (sun != null) g.DrawImage(sun, 620, 40, 120, 120);
            }
            else if( _engine.Level == 3)
            {
                var moon = _assets.Get("moon.png");
                if (moon != null) g.DrawImage(moon, 620, 40, 120, 120);

                // звезды
                var star = _assets.Get("star.png");
                if(star!= null)
                {
                    var rnd = new Random(42);
                    for (int i = 0; i < 40; i++)
                    {
                        int x = rnd.Next(ClientSize.Width);
                        int y = rnd.Next(200);
                        int size = rnd.Next(8, 18);
                        g.DrawImage(star, x, y, size, size);
                    }

                }
            }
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
            // облака
            float o1 = _engine.ParallaxOffset * 0.2f % 220;
            var cloud = _assets.Get("cloud.png");
            for (int i = -1; i < 6; i++)
            {
                if (cloud != null)
                    g.DrawImage(cloud, i * 220 - o1, 80, 200, 100);
                else
                {
                    using (var brush = new SolidBrush(Color.FromArgb(100, Color.LightCyan)))
                    {
                        g.FillEllipse(brush, i * 200 - o1, 80, 150, 60);

                    }
                }
                
            }

            // горы
            float o2 = _engine.ParallaxOffset * 0.35f % 300;
            var mountain = _assets.Get("mountain.png");
            for (int i =-1; i < 5; i++)
            {
                if (mountain != null)
                    g.DrawImage(mountain, i * 300 - (int)o2, ClientSize.Height - 200, 300, 200);
            }

            // кусты
            float o3 = _engine.ParallaxOffset * 0.6f % 180;
            var bush = _assets.Get("bush.png");
            for (int i = -1; i < 7; i++)
            {
                if (bush != null)
                    g.DrawImage(bush, i * 180 - (int)o3, ClientSize.Height - 120, 180, 120);

            }

        }

        private void DrawBird(Graphics g)
        {
            var state = g.Save();
            g.TranslateTransform(_engine.Player.X, _engine.Player.Y);
            g.RotateTransform(_engine.Player.Angle);

            // выбор кадра крыла
            string birdTex = "bird_0.png";
            if (_engine.Player.WingPhase == 1) birdTex = "bird_1.png";
            else if (_engine.Player.WingPhase == 2) birdTex = "bird_2.png";

            var img = _assets.Get(birdTex);
            float r = _engine.Player.Radius * 2.2f;
            if (img != null)
            {
                g.DrawImage(img, -r / 2, -r / 2, r, r);
            }
            else
            {
                using (var body = new SolidBrush(Color.Yellow))
                    g.FillEllipse(body, -r / 2, -r / 2, r, r);
            }

            // щит
            if (_engine.Player.HasShied)
            {
                using (var pen = new Pen(Color.Cyan, 3))
                    g.DrawEllipse(pen, -r / 2 - 4, -r / 2 - 4, r + 8, r + 8);
            }
            
            g.Restore(state);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.ico")));
            this.Name = "MainForm";
            this.ResumeLayout(false);

        }
    }
}
