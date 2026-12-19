using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Flappy_Bird.Controls;
using Flappy_Bird.Core;
using Flappy_Bird.Models;

namespace Flappy_Bird.Forms
{
    /// <summary>Главная форма игры.</summary>
    public class MainForm : Form
    {
        private readonly GameEngine _engine;
        private readonly SoundManager _sound;
        private readonly GameSaveData _save;
        private readonly Timer _timer;
        private readonly AssetManager _assets;
        private DateTime _last;

        private readonly List<PointF> _snow = new List<PointF>();
        private readonly List<PointF> _windParticles = new List<PointF>();
        private readonly List<float> _windPhases = new List<float>();
        private readonly List<PointF> _stars = new List<PointF>();
        private readonly Random _rnd = new Random();
        private float _shakeTime = 0f;

        private Label _lblScore, _lblLevel, _lblHigh;
        private GameButton _btnPlay, _btnLvl1, _btnLvl2, _btnLvl3, _btnSettings, _btnShop, _btnReset, _btnExit;

        private Bitmap _bgCache;
        private Size _bgCacheSize;
        private int _bgCacheLevel = -1;

        private readonly Font _fontTitle = new Font("Segoe UI Semibold", 36, FontStyle.Bold);
        private readonly Font _fontRec = new Font("Segoe UI Semibold", 14, FontStyle.Bold);
        private readonly Font _fontPaused = new Font("Segoe UI Semibold", 32, FontStyle.Bold);
        private readonly Font _fontGameOver = new Font("Segoe UI Semibold", 32, FontStyle.Bold);
        private readonly Font _fontGameOverSub = new Font("Segoe UI Semibold", 18);

        /// <summary>Конструктор главной формы.</summary>
        public MainForm()
        {
            Text = "Flappy Bird";
            ClientSize = new Size(800, 600);
            MinimumSize = new Size(640, 480);
            MaximizeBox = true;
            FormBorderStyle = FormBorderStyle.Sizable;
            DoubleBuffered = true;
            BackColor = Color.SkyBlue;
            KeyPreview = true;
            StartPosition = FormStartPosition.CenterScreen;

            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            UpdateStyles();

            _assets = new AssetManager();

            try
            {
                string icoPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "this.ico");
                if (System.IO.File.Exists(icoPath))
                    Icon = new Icon(icoPath);
                else
                    Icon = _assets.GenerateAppIcon();
            }
            catch { try { Icon = _assets.GenerateAppIcon(); } catch { } }

            _save = GameSaveData.Load();
            _sound = new SoundManager { Volume = _save.Volume };
            _engine = new GameEngine(_save);
            _engine.State = GameState.Menu;

            _engine.OnFlap += () => _sound.PlayFlap();
            _engine.OnScore += () => _sound.PlayScore();
            _engine.OnHit += () =>
            {
                _sound.PlayHit();
                _shakeTime = 0.4f;
                _save.Coins += _engine.Score;
                _save.Save();
            };

            _lblScore = new Label
            {
                ForeColor = Color.White,
                BackColor = Color.FromArgb(120, 0, 0, 0),
                Font = new Font("Segoe UI Semibold", 18, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true,
                Padding = new Padding(8, 2, 8, 2)
            };
            _lblHigh = new Label
            {
                ForeColor = Color.LightGreen,
                BackColor = Color.FromArgb(120, 0, 0, 0),
                Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold),
                Location = new Point(20, 55),
                AutoSize = true,
                Padding = new Padding(8, 2, 8, 2)
            };
            _lblLevel = new Label
            {
                ForeColor = Color.Yellow,
                BackColor = Color.FromArgb(120, 0, 0, 0),
                Font = new Font("Segoe UI Semibold", 14, FontStyle.Bold),
                Location = new Point(20, 90),
                AutoSize = true,
                Padding = new Padding(8, 2, 8, 2)
            };
            Controls.AddRange(new Control[] { _lblScore, _lblLevel, _lblHigh });

            CreateMenuButtons();

            _timer = new Timer { Interval = 16 };
            _timer.Tick += OnTick;
            _last = DateTime.Now;
            _timer.Start();

            KeyDown += OnKeyDown;
            MouseClick += OnMouseClick;

            SetMenuVisible(true);
            UpdateLabels();

            for (int i = 0; i < 25; i++)
                _snow.Add(new PointF(_rnd.Next(ClientSize.Width), _rnd.Next(ClientSize.Height)));

            for (int i = 0; i < 30; i++)
            {
                _windParticles.Add(new PointF(_rnd.Next(ClientSize.Width), _rnd.Next(ClientSize.Height)));
                _windPhases.Add((float)_rnd.NextDouble() * 6.28f);
            }

            for (int i = 0; i < 25; i++)
                _stars.Add(new PointF((float)_rnd.NextDouble(), (float)_rnd.NextDouble()));
        }

        private void CreateMenuButtons()
        {
            Font btnFont = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
            Font smallFont = new Font("Segoe UI Semibold", 10, FontStyle.Bold);

            _btnPlay = MakeButton("▶  ИГРАТЬ", Color.FromArgb(60, 180, 75), btnFont);
            _btnPlay.Click += (s, e) => StartLevel(1);

            _btnShop = MakeButton("◆  МАГАЗИН", Color.FromArgb(150, 90, 200), btnFont);
            _btnShop.Click += (s, e) => OpenShop();

            _btnSettings = MakeButton("⚙  НАСТРОЙКИ", Color.FromArgb(90, 120, 140), btnFont);
            _btnSettings.Click += (s, e) => OpenSettings();

            _btnLvl1 = MakeButton("☀  ДЕНЬ (1)", Color.FromArgb(240, 180, 20), btnFont);
            _btnLvl1.Click += (s, e) => StartLevel(1);

            _btnLvl2 = MakeButton("☾  ВЕЧЕР (2)", Color.FromArgb(230, 120, 30), btnFont);
            _btnLvl2.Click += (s, e) => StartLevel(2);

            _btnLvl3 = MakeButton("☽  НОЧЬ (3)", Color.FromArgb(60, 70, 160), btnFont);
            _btnLvl3.Click += (s, e) => StartLevel(3);

            _btnReset = MakeButton("⟳  СБРОСИТЬ ВСЁ", Color.FromArgb(130, 90, 160), smallFont);
            _btnReset.Click += (s, e) => ResetAll();

            _btnExit = MakeButton("✕  ВЫХОД", Color.FromArgb(220, 60, 50), smallFont);
            _btnExit.Click += (s, e) => Application.Exit();

            Controls.AddRange(new Control[]
            {
                _btnPlay, _btnShop, _btnSettings,
                _btnLvl1, _btnLvl2, _btnLvl3,
                _btnReset, _btnExit
            });

            LayoutMenuButtons();
        }

        private void LayoutMenuButtons()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            int btnW = 220;
            int btnH = 46;
            int gap = 12;
            int colGap = 40;

            int centerX = w / 2;
            int centerY = h / 2;

            int leftX = centerX - btnW - colGap / 2;
            int rightX = centerX + colGap / 2;

            int startY = centerY - 100;

            // Левая колонка: 3 кнопки
            _btnPlay.Location = new Point(leftX, startY);
            _btnShop.Location = new Point(leftX, startY + (btnH + gap));
            _btnSettings.Location = new Point(leftX, startY + (btnH + gap) * 2);

            // Правая колонка: 3 уровня
            _btnLvl1.Location = new Point(rightX, startY);
            _btnLvl2.Location = new Point(rightX, startY + (btnH + gap));
            _btnLvl3.Location = new Point(rightX, startY + (btnH + gap) * 2);

            // Нижний ряд (4-й ряд): сброс и выход
            int bottomY = startY + (btnH + gap) * 3 + 10;
            _btnReset.Location = new Point(leftX, bottomY);
            _btnExit.Location = new Point(rightX, bottomY);

            foreach (var b in new[] { _btnPlay, _btnShop, _btnSettings, _btnLvl1, _btnLvl2, _btnLvl3, _btnReset, _btnExit })
                b.Size = new Size(btnW, btnH);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_btnPlay != null)
                LayoutMenuButtons();

            if (_engine != null)
                _engine.Rescale(ClientSize.Width, ClientSize.Height);
        }

        private GameButton MakeButton(string text, Color baseColor, Font font)
        {
            return new GameButton
            {
                Text = text,
                BaseColor = baseColor,
                Font = font,
                TabStop = false
            };
        }

        private void OpenSettings()
        {
            using (var sf = new SettingsForm(_save))
            {
                if (sf.ShowDialog() == DialogResult.OK)
                {
                    _sound.Volume = _save.Volume;
                    _sound.ApplyBgmVolume();
                    _save.Save();
                }
            }
        }

        private void OpenShop()
        {
            using (var sf = new ShopForm(_save, _assets))
            {
                sf.ShowDialog();
            }
        }

        private void OpenCase()
        {
            if (!_save.TryOpenCase(out int skin))
            {
                MessageBox.Show("Недостаточно монет для кейса!", "Кейс",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _save.Save();

            using (var cf = new CaseForm(_save, _assets, skin))
            {
                cf.ShowDialog();
            }
        }

        private void SetMenuVisible(bool visible)
        {
            _btnPlay.Visible = visible;
            _btnShop.Visible = visible;
            _btnSettings.Visible = visible;
            _btnLvl1.Visible = visible;
            _btnLvl2.Visible = visible;
            _btnLvl3.Visible = visible;
            _btnReset.Visible = visible;
            _btnExit.Visible = visible;

            _btnLvl2.Enabled = _save.UnblockLevel >= 2;
            _btnLvl3.Enabled = _save.UnblockLevel >= 3;

            _lblScore.Visible = !visible;
            _lblLevel.Visible = !visible;
            _lblHigh.Visible = !visible;
        }

        private void ResetAll()
        {
            var result = MessageBox.Show(
                "Сбросить весь прогресс?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            _save.HighScore = 0;
            _save.Coins = 0;
            _save.UnblockLevel = 1;
            _save.SelectedSkin = 0;
            _save.UnlockedSkins = new List<int> { 0 };
            _save.LimitedSkins = new List<int>();
            _save.CasesOpened = 0;
            _save.Volume = 80;
            _save.GravityMultiplier = 1.0f;
            _save.PipeGap = 160;
            _save.ScrollSpeed = 200f;
            _save.Save();

            _sound.Volume = _save.Volume;
            _sound.StopBgm();
            _engine.State = GameState.Menu;
            SetMenuVisible(true);
            UpdateLabels();
            Invalidate();
        }

        private void OnMouseClick(object sender, MouseEventArgs e)
        {
            if (_engine.State == GameState.Menu) return;
            if (_engine.State == GameState.GameOver) { BackToMenu(); return; }
            if (_engine.State == GameState.Playing) _engine.Jump();
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11)
            {
                if (FormBorderStyle == FormBorderStyle.None)
                {
                    FormBorderStyle = FormBorderStyle.Sizable;
                    WindowState = FormWindowState.Normal;
                }
                else
                {
                    FormBorderStyle = FormBorderStyle.None;
                    WindowState = FormWindowState.Maximized;
                }
                return;
            }

            if (e.KeyCode == Keys.Space)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (_engine.State == GameState.Menu) StartLevel(1);
                else if (_engine.State == GameState.GameOver) BackToMenu();
                else if (_engine.State == GameState.Playing) _engine.Jump();
                else if (_engine.State == GameState.Paused) _engine.State = GameState.Playing;
            }
            else if (e.KeyCode == Keys.R) BackToMenu();
            else if (e.KeyCode == Keys.P)
            {
                if (_engine.State == GameState.Playing) _engine.State = GameState.Paused;
                else if (_engine.State == GameState.Paused) _engine.State = GameState.Playing;
            }
            else if (e.KeyCode == Keys.D1) StartLevel(1);
            else if (e.KeyCode == Keys.D2 && _save.UnblockLevel >= 2) StartLevel(2);
            else if (e.KeyCode == Keys.D3 && _save.UnblockLevel >= 3) StartLevel(3);
        }

        private void BackToMenu()
        {
            _engine.State = GameState.Menu;
            _sound.StopBgm();
            SetMenuVisible(true);
        }

        private void StartLevel(int level)
        {
            _engine.Level = level;
            _engine.ResetLevel();
            SetMenuVisible(false);
            BackColor = level == 1 ? Color.SkyBlue : level == 2 ? Color.Orange : Color.MidnightBlue;
            _sound.StartBgm();
            _bgCacheLevel = -1;
            _engine.Rescale(ClientSize.Width, ClientSize.Height);
        }

        private void OnTick(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            float dt = (float)(now - _last).TotalSeconds;
            _last = now;

            if (dt > 0.05f) dt = 0.05f;

            for (int i = _snow.Count - 1; i >= 0; i--)
            {
                var p = _snow[i];
                p.X -= 40 * dt;
                p.Y += 60 * dt;

                if (p.Y > ClientSize.Height || p.X < 0)
                    p = new PointF(_rnd.Next(ClientSize.Width), -_rnd.Next(20, 80));

                _snow[i] = p;
            }

            if (_engine.Level == 3 && _engine.State == GameState.Playing)
            {
                float wind = _engine.Wind;
                float speed = 300f + Math.Abs(wind) * 400f;

                for (int i = 0; i < _windParticles.Count; i++)
                {
                    var p = _windParticles[i];
                    float phase = _windPhases[i];

                    p.X -= speed * dt;
                    p.Y += (float)Math.Sin(p.X * 0.01f + phase) * 30f * dt;

                    if (p.X < -50)
                    {
                        p.X = ClientSize.Width + 50;
                        p.Y = _rnd.Next(ClientSize.Height);
                    }

                    _windParticles[i] = p;
                }
            }

            if (_shakeTime > 0) _shakeTime -= dt;

            _engine.Update(dt, ClientSize.Width, ClientSize.Height);

            if (_engine.State == GameState.Playing)
            {
                if (_engine.Score >= 10 && _save.UnblockLevel < 2)
                {
                    _save.UnblockLevel = 2;
                    _save.Save();
                }
                if (_engine.Score >= 20 && _save.UnblockLevel < 3)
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

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.Low;
            g.CompositingQuality = CompositingQuality.HighSpeed;
            g.PixelOffsetMode = PixelOffsetMode.HighSpeed;

            var stateShake = g.Save();
            if (_shakeTime > 0)
            {
                float sx = (float)(_rnd.NextDouble() - 0.5) * 10 * _shakeTime * 2;
                float sy = (float)(_rnd.NextDouble() - 0.5) * 10 * _shakeTime * 2;
                g.TranslateTransform(sx, sy);
            }

            EnsureBackgroundCache();
            if (_bgCache != null)
                g.DrawImageUnscaled(_bgCache, 0, 0);

            DrawParallax(g);
            DrawWeather(g);
            DrawWind(g);

            foreach (var pipe in _engine.Pipes)
            {
                DrawPipe(g, pipe, false);
                DrawPipe(g, pipe, true);
            }

            foreach (var c in _engine.Coins)
            {
                string tex = c.Type == BonusType.Shield ? "shield.png" :
                             c.Type == BonusType.Small ? "small.png" : "coin.png";
                var img = _assets.Get(tex);
                if (img != null)
                {
                    using (var glow = new SolidBrush(Color.FromArgb(80, Color.Gold)))
                        g.FillEllipse(glow, c.X - c.Rarius * 1.5f, c.Y - c.Rarius * 1.5f, c.Rarius * 3, c.Rarius * 3);
                    g.DrawImage(img, c.X - c.Rarius, c.Y - c.Rarius, c.Rarius * 2, c.Rarius * 2);
                }
            }

            DrawBird(g);

            if (_engine.State == GameState.Menu) DrawMenu(g);
            else if (_engine.State == GameState.Paused) DrawPaused(g);
            else if (_engine.State == GameState.GameOver) DrawGameOver(g);

            g.Restore(stateShake);
        }

        private void EnsureBackgroundCache()
        {
            if (_bgCache != null && _bgCacheSize == ClientSize && _bgCacheLevel == _engine.Level)
                return;

            _bgCache?.Dispose();
            _bgCacheSize = ClientSize;
            _bgCacheLevel = _engine.Level;

            int w = Math.Max(1, ClientSize.Width);
            int h = Math.Max(1, ClientSize.Height);
            _bgCache = new Bitmap(w, h);

            using (var g = Graphics.FromImage(_bgCache))
            {
                DrawBackground(g);
            }
        }
        private void DrawWind(Graphics g)
        {
            if (_engine.Level != 3 || _engine.State != GameState.Playing) return;

            float wind = _engine.Wind;
            float dir = wind >= 0 ? 1f : -1f;

            foreach (var p in _windParticles)
            {
                // Длина и прозрачность зависят от силы ветра
                float len = 30f + Math.Abs(wind) * 80f;
                int alpha = 40 + (int)(Math.Abs(wind) * 120);

                using (var pen = new Pen(Color.FromArgb(alpha, Color.White), 1.5f))
                {
                    // Изогнутая линия (лёгкая синусоида)
                    var points = new[]
                    {
                new PointF(p.X, p.Y),
                new PointF(p.X + len * dir * 0.5f, p.Y + (float)Math.Sin(p.X * 0.02f) * 4f),
                new PointF(p.X + len * dir, p.Y)
            };
                    g.DrawCurve(pen, points);
                }
            }
        }
        private void DrawWeather(Graphics g)
        {
            if (_engine.Level == 3 && _engine.State == GameState.Playing)
            {
                var snow = _assets.Get("snow.png");
                if (snow != null)
                {
                    foreach (var p in _snow)
                        g.DrawImage(snow, p.X, p.Y, 8, 8);
                }
            }
        }

        private void DrawPipe(Graphics g, Pipe pipe, bool bottom)
        {
            string suffix = _engine.Level == 1 ? "" : _engine.Level == 2 ? "_evening" : "_night";
            var body = _assets.Get($"pipe_body{suffix}.png");
            var cap = _assets.Get($"pipe_cap{suffix}.png");
            if (body == null || cap == null) return;

            float x = pipe.X;
            float w = pipe.Width;
            int capH = 30;

            if (!bottom)
            {
                float capY = pipe.GapY - capH;
                g.DrawImage(body, x, 0, w, capY + 2);
                g.DrawImage(cap, x, capY, w, capH);
            }
            else
            {
                float capY = pipe.GapY + pipe.GapHeight;
                g.DrawImage(cap, x, capY, w, capH);
                g.DrawImage(body, x, capY + capH - 2, w, ClientSize.Height - (capY + capH - 2));
            }
        }

        private void DrawBackground(Graphics g)
        {
            Color top, bottom;
            if (_engine.Level == 1)
            {
                top = Color.FromArgb(110, 190, 255);
                bottom = Color.FromArgb(220, 245, 255);
            }
            else if (_engine.Level == 2)
            {
                top = Color.FromArgb(255, 120, 50);
                bottom = Color.FromArgb(255, 215, 150);
            }
            else
            {
                top = Color.FromArgb(8, 12, 35);
                bottom = Color.FromArgb(30, 40, 80);
            }

            using (var brush = new LinearGradientBrush(
                new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), top, bottom, 90f))
            {
                g.FillRectangle(brush, 0, 0, ClientSize.Width, ClientSize.Height);
            }

            if (_engine.Level == 1)
            {
                var sun = _assets.Get("sun.png");
                if (sun != null) g.DrawImage(sun, 620, 40, 140, 140);
            }
            else if (_engine.Level == 2)
            {
                using (var glow = new SolidBrush(Color.FromArgb(90, Color.Yellow)))
                    g.FillEllipse(glow, 560, 80, 200, 200);
                using (var sun = new SolidBrush(Color.FromArgb(255, 210, 90)))
                    g.FillEllipse(sun, 610, 130, 100, 100);
            }
            else
            {
                var moon = _assets.Get("moon.png");
                if (moon != null) g.DrawImage(moon, 620, 40, 140, 140);

                var star = _assets.Get("star.png");
                if (star != null)
                {
                    foreach (var s in _stars)
                    {
                        int x = (int)(s.X * ClientSize.Width);
                        int y = (int)(s.Y * 240);
                        int size = 8 + (int)(s.X * 10);
                        g.DrawImage(star, x, y, size, size);
                    }
                }
            }
        }

        private void DrawParallax(Graphics g)
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            float o0 = _engine.ParallaxOffset * 0.08f % 300;
            var cloudSoft = _assets.Get("cloud_soft.png");
            if (cloudSoft != null)
            {
                for (int i = -1; i * 300 - o0 < w + 300; i++)
                    g.DrawImage(cloudSoft, i * 300 - (int)o0, 50 + (i % 2) * 40, 302, 110);
            }

            float o1 = _engine.ParallaxOffset * 0.15f % 280;
            var cloud = _assets.Get("cloud.png");
            if (cloud != null)
            {
                for (int i = -1; i * 280 - o1 < w + 280; i++)
                    g.DrawImage(cloud, i * 280 - (int)o1, 90, 282, 120);
            }

            float oFar = _engine.ParallaxOffset * 0.22f % 500;
            var mFar = _assets.Get("mountain_far.png");
            if (mFar != null)
            {
                for (int i = -1; i * 500 - oFar < w + 500; i++)
                    g.DrawImage(mFar, i * 500 - (int)oFar, h - 360, 502, 260);
            }

            float o2 = _engine.ParallaxOffset * 0.35f % 360;
            var mountain = _assets.Get("mountain.png");
            if (mountain != null)
            {
                for (int i = -1; i * 360 - o2 < w + 360; i++)
                    g.DrawImage(mountain, i * 360 - (int)o2, h - 300, 362, 260);
            }

            float o3 = _engine.ParallaxOffset * 0.55f % 220;
            var bush = _assets.Get(_engine.Level == 3 ? "bush_dark.png" : "bush.png");
            if (bush != null)
            {
                for (int i = -1; i * 220 - o3 < w + 220; i++)
                    g.DrawImage(bush, i * 220 - (int)o3, h - 170, 222, 130);
            }

            float oGround = _engine.ParallaxOffset * 0.75f % 400;
            var ground = _assets.Get("ground.png");
            if (ground != null)
            {
                for (int i = -1; i * 400 - oGround < w + 400; i++)
                    g.DrawImage(ground, i * 400 - (int)oGround, h - 120, 402, 120);
            }
        }

        private void DrawBird(Graphics g)
        {
            var state = g.Save();
            g.TranslateTransform(_engine.Player.X, _engine.Player.Y);
            g.RotateTransform(_engine.Player.Angle);

            float r = _engine.Player.Radius * 3.2f;

            if (_save.SelectedSkin >= 10)
            {
                using (var glow = new SolidBrush(Color.FromArgb(80, Color.Gold)))
                    g.FillEllipse(glow, -r / 2 - 10, -r / 2 - 10, r + 20, r + 20);
            }

            var img = _assets.GenerateBirdForSkin(_save.SelectedSkin, _engine.Player.WingPhase);
            if (img != null)
                g.DrawImage(img, -r / 2, -r / 2, r, r);
            else
            {
                using (var body = new SolidBrush(Color.Yellow))
                    g.FillEllipse(body, -r / 2, -r / 2, r, r);
            }

            if (_engine.Player.HasShied)
            {
                using (var pen = new Pen(Color.Cyan, 4))
                    g.DrawEllipse(pen, -r / 2 - 6, -r / 2 - 6, r + 12, r + 12);
            }
            g.Restore(state);
        }

        private void DrawMenu(Graphics g)
        {
            using (var brush = new SolidBrush(Color.FromArgb(160, 0, 0, 0)))
                g.FillRectangle(brush, 0, 0, ClientSize.Width, ClientSize.Height);

            // Заголовок
            string title = "FLAPPY BIRD";
            var size = g.MeasureString(title, _fontTitle);
            float x = (ClientSize.Width - size.Width) / 2f;
            float y = 40f;

            using (var shadow = new SolidBrush(Color.FromArgb(160, Color.Black)))
                g.DrawString(title, _fontTitle, shadow, x + 4, y + 4);

            using (var brush = new LinearGradientBrush(
                new Rectangle((int)x, (int)y, (int)size.Width, (int)size.Height),
                Color.FromArgb(255, 240, 120), Color.FromArgb(255, 160, 40), 90f))
            {
                g.DrawString(title, _fontTitle, brush, x, y);
            }

            // Рекорд — ниже заголовка
            string rec = "РЕКОРД: " + _save.HighScore;
            var sizeRec = g.MeasureString(rec, _fontRec);
            float recX = (ClientSize.Width - sizeRec.Width) / 2f;
            float recY = y + size.Height + 10f;

            using (var shadow = new SolidBrush(Color.FromArgb(150, Color.Black)))
                g.DrawString(rec, _fontRec, shadow, recX + 2, recY + 2);

            using (var brush = new SolidBrush(Color.FromArgb(255, 230, 120)))
                g.DrawString(rec, _fontRec, brush, recX, recY);
        }

        private void DrawPaused(Graphics g)
        {
            using (var brush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
                g.FillRectangle(brush, 0, 0, ClientSize.Width, ClientSize.Height);

            string t = "ПАУЗА";
            var size = g.MeasureString(t, _fontPaused);
            float x = (ClientSize.Width - size.Width) / 2f;

            using (var brush = new SolidBrush(Color.White))
                g.DrawString(t, _fontPaused, brush, x, 260);
        }

        private void DrawGameOver(Graphics g)
        {
            using (var brush = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
                g.FillRectangle(brush, 0, 0, ClientSize.Width, ClientSize.Height);

            string t = "GAME OVER";
            var size = g.MeasureString(t, _fontGameOver);
            float x = (ClientSize.Width - size.Width) / 2f;

            using (var brush = new SolidBrush(Color.Red))
                g.DrawString(t, _fontGameOver, brush, x, 200);

            string t2 = $"Счет: {_engine.Score}\nSPACE / клик - в меню";
            var size2 = g.MeasureString(t2, _fontGameOverSub);
            float x2 = (ClientSize.Width - size2.Width) / 2f;

            using (var brush = new SolidBrush(Color.White))
                g.DrawString(t2, _fontGameOverSub, brush, x2, 280);
        }
    }
}