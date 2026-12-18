using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Flappy_Bird.Core;
using Flappy_Bird.Models;

namespace Flappy_Bird.Forms
{
    public class MainForm : Form
    {
        private readonly GameEngine _engine;
        private readonly SoundManager _sound;
        private readonly GameSaveData _save;
        private readonly Timer _timer;
        private readonly AssetManager _assets;
        private DateTime _last;

        // Частицы (снег/искры)
        private readonly List<PointF> _snow = new List<PointF>();
        private readonly List<PointF> _sparks = new List<PointF>();
        private readonly Random _rnd = new Random();

        // Тряска экрана
        private float _shakeTime = 0f;

        private Label _lblScore, _lblLevel, _lblHigh;
        private Button _btnPlay, _btnLvl1, _btnLvl2, _btnLvl3, _btnSettings, _btnExit;
        private Button _btnShop;

        private Button _btnReset;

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

            _assets = new AssetManager();
            try
            {
                if (System.IO.File.Exists("this.ico"))
                    Icon = new Icon("this.ico");
                else
                    Icon = _assets.GenerateAppIcon();
            }
            catch { }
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
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true,
                Padding = new Padding(8, 2, 8, 2)
            };
            _lblHigh = new Label
            {
                ForeColor = Color.LightGreen,
                BackColor = Color.FromArgb(120, 0, 0, 0),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, 55),
                AutoSize = true,
                Padding = new Padding(8, 2, 8, 2)
            };
            _lblLevel = new Label
            {
                ForeColor = Color.Yellow,
                BackColor = Color.FromArgb(120, 0, 0, 0),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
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

            // Инициализация частиц
            for (int i = 0; i < 60; i++)
                _snow.Add(new PointF(_rnd.Next(ClientSize.Width), _rnd.Next(ClientSize.Height)));
        }

        private void LayoutMenuButtons()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            int btnW = 220;
            int btnH = 46;
            int gap = 12;
            int colGap = 40;

            // Центр экрана
            int centerX = w / 2;
            int centerY = h / 2;

            // Левая колонка
            int leftX = centerX - btnW - colGap / 2;
            // Правая колонка
            int rightX = centerX + colGap / 2;

            // Верхняя точка — чуть выше центра
            int startY = centerY - 140;

            _btnPlay.Location = new Point(leftX, startY);
            _btnShop.Location = new Point(leftX, startY + (btnH + gap));
            _btnSettings.Location = new Point(leftX, startY + (btnH + gap) * 2);

            _btnLvl1.Location = new Point(rightX, startY);
            _btnLvl2.Location = new Point(rightX, startY + (btnH + gap));
            _btnLvl3.Location = new Point(rightX, startY + (btnH + gap) * 2);

            // Нижний ряд
            int bottomY = startY + (btnH + gap) * 3 + 10;
            _btnReset.Location = new Point(leftX, bottomY);
            _btnExit.Location = new Point(rightX, bottomY);

            foreach (var b in new[] { _btnPlay, _btnShop, _btnSettings, _btnLvl1, _btnLvl2, _btnLvl3, _btnReset, _btnExit })
                b.Size = new Size(btnW, btnH);
        }


        private void CreateMenuButtons()
        {
            Font btnFont = new Font("Segoe UI", 13, FontStyle.Bold);
            Font smallFont = new Font("Segoe UI", 11, FontStyle.Bold);

            _btnPlay = MakeButton("▶  ИГРАТЬ", 0, 0, 220, 52, Color.FromArgb(60, 180, 75), btnFont);
            _btnPlay.Click += (s, e) => StartLevel(1);

            _btnShop = MakeButton("🛒  Магазин", 0, 0, 220, 46, Color.FromArgb(150, 90, 200), btnFont);
            _btnShop.Click += (s, e) => OpenShop();

            _btnSettings = MakeButton("⚙  Настройки", 0, 0, 220, 46, Color.FromArgb(90, 120, 140), btnFont);
            _btnSettings.Click += (s, e) => OpenSettings();

            _btnLvl1 = MakeButton("☀  День (Ур. 1)", 0, 0, 220, 46, Color.FromArgb(240, 180, 20), btnFont);
            _btnLvl1.Click += (s, e) => StartLevel(1);

            _btnLvl2 = MakeButton("🌅  Вечер (Ур. 2)", 0, 0, 220, 46, Color.FromArgb(230, 120, 30), btnFont);
            _btnLvl2.Click += (s, e) => StartLevel(2);

            _btnLvl3 = MakeButton("🌙  Ночь (Ур. 3)", 0, 0, 220, 46, Color.FromArgb(60, 70, 160), btnFont);
            _btnLvl3.Click += (s, e) => StartLevel(3);

            _btnReset = MakeButton("♻  Сбросить всё", 0, 0, 220, 46, Color.FromArgb(130, 90, 160), smallFont);
            _btnReset.Click += (s, e) => ResetAll();

            _btnExit = MakeButton("✖  Выход", 0, 0, 220, 46, Color.FromArgb(220, 60, 50), smallFont);
            _btnExit.Click += (s, e) => Application.Exit();

            Controls.AddRange(new Control[]
            {
        _btnPlay, _btnShop, _btnSettings,
        _btnLvl1, _btnLvl2, _btnLvl3,
        _btnReset, _btnExit
            });
            LayoutMenuButtons();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_btnPlay != null)
                LayoutMenuButtons();
        }

        private Button MakeButton(string text, int x, int y, int w, int h, Color backColor, Font font)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                Font = font,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                TabStop = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor, 0.25f);
            btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor, 0.1f);
            return btn;
        }

        private void OpenSettings()
        {
            using (var sf = new SettingsForm(_save))
            {
                if (sf.ShowDialog() == DialogResult.OK)
                {
                    _sound.Volume = _save.Volume;
                    _save.Save();
                }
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
                "Сбросить весь прогресс? Рекорд, монеты, скины и уровни будут удалены.",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes) return;

            _save.HighScore = 0;
            _save.Coins = 0;
            _save.UnblockLevel = 1;
            _save.SelectedSkin = 0;
            _save.UnlockedSkins = new System.Collections.Generic.List<int> { 0 };
            _save.Volume = 80;
            _save.GravityMultiplier = 1.0f;
            _save.PipeGap = 160;
            _save.ScrollSpeed = 200f;
            _save.Save();

            _sound.Volume = _save.Volume;
            _engine.State = GameState.Menu;
            SetMenuVisible(true);
            UpdateLabels();
            Invalidate();
        }

        private void OpenShop()
        {
            using (var sf = new ShopForm(_save, _assets))
            {
                sf.ShowDialog();
            }
        }

        private void OnMouseClick(object sender, MouseEventArgs e)
        {
            if (_engine.State == GameState.Menu) return;
            if (_engine.State == GameState.GameOver) { BackToMenu(); return; }
            if (_engine.State == GameState.Playing) _engine.Jump();
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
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

        }

        private void BackToMenu()
        {
            _engine.State = GameState.Menu;
            SetMenuVisible(true);
        }

        private void StartLevel(int level)
        {
            _engine.Level = level;
            _engine.ResetLevel();
            SetMenuVisible(false);
            BackColor = level == 1 ? Color.SkyBlue : level == 2 ? Color.Orange : Color.MidnightBlue;
        }

        private void SpawnSparks()
        {
            for (int i = 0; i < 5; i++)
                _sparks.Add(new PointF(_engine.Player.X, _engine.Player.Y));
        }

        private void OnTick(object sender, EventArgs e)
        {
            var now = DateTime.Now;
            float dt = (float)(now - _last).TotalSeconds;
            _last = now;

            // Обновление частиц
            for (int i = _snow.Count - 1; i >= 0; i--)
            {
                var p = _snow[i];
                p.X -= 40 * dt;
                p.Y += 60 * dt;

                if (p.Y > ClientSize.Height || p.X < 0)
                {
                    // Пересоздаём в случайном месте сверху/справа по всей ширине
                    p = new PointF(_rnd.Next(ClientSize.Width), -_rnd.Next(20, 80));
                }
                _snow[i] = p;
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
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Тряска экрана
            var stateShake = g.Save();
            if (_shakeTime > 0)
            {
                float sx = (float)(_rnd.NextDouble() - 0.5) * 10 * _shakeTime * 2;
                float sy = (float)(_rnd.NextDouble() - 0.5) * 10 * _shakeTime * 2;
                g.TranslateTransform(sx, sy);
            }

            DrawBackground(g);
            DrawParallax(g);
            DrawWeather(g);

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
                    // Свечение вокруг монеты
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

        private void DrawSparks(Graphics g)
        {
            var spark = _assets.Get("spark.png");
            if (spark == null) return;
            foreach (var p in _sparks)
                g.DrawImage(spark, p.X - 6, p.Y - 6, 12, 12);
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
                // Верхняя труба
                float capY = pipe.GapY - capH;
                // Тело рисуем с перекрытием 2px под крышку
                g.DrawImage(body, x, 0, w, capY + 2);
                g.DrawImage(cap, x, capY, w, capH);
            }
            else
            {
                // Нижняя труба
                float capY = pipe.GapY + pipe.GapHeight;
                g.DrawImage(cap, x, capY, w, capH);
                // Тело с перекрытием 2px под крышку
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
                    var rnd = new Random(42);
                    for (int i = 0; i < 50; i++)
                    {
                        int x = rnd.Next(ClientSize.Width);
                        int y = rnd.Next(240);
                        int size = rnd.Next(8, 18);
                        g.DrawImage(star, x, y, size, size);
                    }
                }
            }
        }

        private void DrawParallax(Graphics g)
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;

            // 1. Дальние облака
            float o0 = _engine.ParallaxOffset * 0.08f % 300;
            var cloudSoft = _assets.Get("cloud_soft.png");
            if (cloudSoft != null)
            {
                for (int i = -1; i * 300 - o0 < ClientSize.Width + 300; i++)
                    g.DrawImage(cloudSoft, i * 300 - (int)o0, 50 + (i % 2) * 40, 302, 110);
            }

            // 2. Облака ближе
            float o1 = _engine.ParallaxOffset * 0.15f % 280;
            var cloud = _assets.Get("cloud.png");
            if (cloud != null)
            {
                for (int i = -1; i * 280 - o1 < ClientSize.Width + 280; i++)
                    g.DrawImage(cloud, i * 280 - (int)o1, 90, 282, 120);
            }

            // 3. Далёкие горы
            float oFar = _engine.ParallaxOffset * 0.22f % 500;
            var mFar = _assets.Get("mountain_far.png");
            if (mFar != null)
            {
                for (int i = -1; i * 500 - oFar < ClientSize.Width + 500; i++)
                    g.DrawImage(mFar, i * 500 - (int)oFar, ClientSize.Height - 360, 502, 260);
            }

            // 4. Ближние горы
            float o2 = _engine.ParallaxOffset * 0.35f % 360;
            var mountain = _assets.Get("mountain.png");
            if (mountain != null)
            {
                for (int i = -1; i * 360 - o2 < ClientSize.Width + 360; i++)
                    g.DrawImage(mountain, i * 360 - (int)o2, ClientSize.Height - 300, 362, 260);
            }

            // 5. Кусты
            float o3 = _engine.ParallaxOffset * 0.55f % 220;
            var bush = _assets.Get(_engine.Level == 3 ? "bush_dark.png" : "bush.png");
            if (bush != null)
            {
                for (int i = -1; i * 220 - o3 < ClientSize.Width + 220; i++)
                    g.DrawImage(bush, i * 220 - (int)o3, ClientSize.Height - 170, 222, 130);
            }

            // 6. Земля (бесшовная, перекрытие 2px)
            float oGround = _engine.ParallaxOffset * 0.75f % 400;
            var ground = _assets.Get("ground.png");
            if (ground != null)
            {
                for (int i = -1; i * 400 - oGround < ClientSize.Width + 400; i++)
                    g.DrawImage(ground, i * 400 - (int)oGround, ClientSize.Height - 120, 402, 120);
            }
        }

        private void DrawBird(Graphics g)
        {
            var state = g.Save();
            g.TranslateTransform(_engine.Player.X, _engine.Player.Y);
            g.RotateTransform(_engine.Player.Angle);

            string birdTex = "bird_0.png";
            if (_engine.Player.WingPhase == 1) birdTex = "bird_1.png";
            else if (_engine.Player.WingPhase == 2) birdTex = "bird_2.png";

            var img = _assets.GenerateBirdForSkin(_save.SelectedSkin, _engine.Player.WingPhase);
            float r = _engine.Player.Radius * 3.2f;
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
            using (var font = new Font("Segoe UI", 36, FontStyle.Bold))
            {
                string title = "FLAPPY BIRD";
                var size = g.MeasureString(title, font);
                float x = (ClientSize.Width - size.Width) / 2f;
                float y = 60f;

                using (var shadow = new SolidBrush(Color.FromArgb(120, Color.Black)))
                    g.DrawString(title, font, shadow, x + 3, y + 3);

                using (var brush = new SolidBrush(Color.White))
                    g.DrawString(title, font, brush, x, y);
            }

            // Рекорд — ниже заголовка, с запасом
            using (var font = new Font("Segoe UI", 14, FontStyle.Bold))
            {
                string rec = "Рекорд: " + _save.HighScore;
                var size = g.MeasureString(rec, font);
                float x = (ClientSize.Width - size.Width) / 2f;
                float y = 60f + 70f; // заголовок ~70px высотой

                using (var brush = new SolidBrush(Color.FromArgb(230, Color.White)))
                    g.DrawString(rec, font, brush, x, y);
            }
        }

        private void DrawPaused(Graphics g)
        {
            using (var brush = new SolidBrush(Color.FromArgb(150, 0, 0, 0)))
                g.FillRectangle(brush, 0, 0, ClientSize.Width, ClientSize.Height);
            using (var font = new Font("Segoe UI", 32, FontStyle.Bold))
            {
                string t = "ПАУЗА";
                var size = g.MeasureString(t, font);
                float x = (ClientSize.Width - size.Width) / 2f;
                using (var brush = new SolidBrush(Color.White))
                    g.DrawString(t, font, brush, x, 260);
            }
        }

        private void DrawGameOver(Graphics g)
        {
            using (var brush = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
                g.FillRectangle(brush, 0, 0, ClientSize.Width, ClientSize.Height);

            using (var font = new Font("Segoe UI", 32, FontStyle.Bold))
            {
                string t = "GAME OVER";
                var size = g.MeasureString(t, font);
                float x = (ClientSize.Width - size.Width) / 2f;
                using (var brush = new SolidBrush(Color.Red))
                    g.DrawString(t, font, brush, x, 200);
            }

            using (var font = new Font("Segoe UI", 18))
            {
                string t = $"Счет: {_engine.Score}\nSPACE / клик - в меню";
                var size = g.MeasureString(t, font);
                float x = (ClientSize.Width - size.Width) / 2f;
                using (var brush = new SolidBrush(Color.White))
                    g.DrawString(t, font, brush, x, 280);
            }
        }
    }
}