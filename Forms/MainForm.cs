using Flappy_Bird.Core;
using Flappy_Bird.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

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
        private readonly AssetManager _assets;

        private Label _lblScore;
        private Label _lblLevel;
        private Label _lblHigh;

        private Button _btnPlay;
        private Button _btnLvl1;
        private Button _btnLvl2;
        private Button _btnLvl3;
        private Button _btnSettings;
        private Button _btnExit;


        /// <summary>
        /// Конструктор формы.
        /// </summary>
        public MainForm()
        {
            Text = "Flappy Bird";
            ClientSize = new Size(800, 600);
            MinimumSize = new Size(800, 600);
            MaximizeBox = false;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            DoubleBuffered = true;
            BackColor = Color.SkyBlue;
            KeyPreview = true;
            StartPosition = FormStartPosition.CenterScreen;

            _assets = new AssetManager();
            _save = GameSaveData.Load();
            _sound = new SoundManager { Volume = _save.Volume };
            _engine = new GameEngine(_save);
            _engine.State = GameState.Menu;


            _engine.OnFlap += () => _sound.PlayFlap();
            _engine.OnScore += () => _sound.PlayScore();
            _engine.OnHit += () => _sound.PlayHit();
            _engine.OnNewHighScore += () => _sound.PlayScore();

            _lblScore = new Label
            {
                ForeColor = Color.White,
                BackColor = Color.FromArgb(120, 0, 0, 0),
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true,
                Padding = new Padding(6, 2, 6, 2)
            };
            _lblHigh = new Label
            {
                ForeColor = Color.LightGreen,
                BackColor = Color.FromArgb(120, 0, 0, 0),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, 55),
                AutoSize = true,
                Padding = new Padding(6, 2, 6, 2)
            };
            _lblLevel = new Label
            {
                ForeColor = Color.Yellow,
                BackColor = Color.FromArgb(120, 0, 0, 0),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, 90),
                AutoSize = true,
                Padding = new Padding(6, 2, 6, 2)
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
            InitializeComponent();
        }

        private void CreateMenuButtons()
        {
            Font btnFont = new Font("Segoe UI",14,FontStyle.Bold);

            _btnPlay = MakeButton("▶ ИГРАТЬ", 300, 200, 200, 50, Color.FromArgb(76, 175, 80), btnFont);
            _btnPlay.Click += (s, e) => StartLevel(1);

            _btnLvl1 = MakeButton("День (Ур. 1)", 300, 260, 200, 40, Color.FromArgb(255, 193, 7), btnFont);
            _btnLvl1.Click += (s, e) => StartLevel(1);

            _btnLvl2 = MakeButton("Вечер (Ур. 2)", 300, 305, 200, 40, Color.FromArgb(255, 152, 0), btnFont);
            _btnLvl2.Click += (s, e) => StartLevel(2);

            _btnLvl3 = MakeButton("Ночь (Ур. 3)", 300, 350, 200, 40, Color.FromArgb(63, 81, 181), btnFont);
            _btnLvl3.Click += (s, e) => StartLevel(3);

            _btnSettings = MakeButton("⨀ Настройки", 300, 400, 200, 40, Color.FromArgb(96, 125, 139), btnFont);
            _btnSettings.Click +=  (s, e) => OpenSettings();

            _btnExit = MakeButton("❌ Выход", 300, 450, 200, 40, Color.FromArgb(244, 67, 54), btnFont);
            _btnExit.Click += (s, e) => Application.Exit();

            Controls.AddRange(new Control[]
            {
                _btnPlay,_btnLvl1,_btnLvl2,_btnLvl3,_btnSettings,_btnExit
            });
        }

        private Button MakeButton(string text,int x,int y, int w, int h,Color backColor,Font font)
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
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor, 0.2f);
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
            _btnLvl1.Visible = visible;
            _btnLvl2.Visible = visible;
            _btnLvl3.Visible = visible;
            _btnSettings.Visible = visible;
            _btnExit.Visible = visible;

            _btnLvl2.Enabled = _save.UnblockLevel >= 2;
            _btnLvl3.Enabled = _save.UnblockLevel >= 3;

            _lblScore.Visible = !visible;
            _lblLevel.Visible = !visible;
            _lblHigh.Visible = !visible;
               

        }
        private void OnMouseClick(object sender, MouseEventArgs e)
        {
            if (_engine.State == GameState.Menu)
                return;
            if (_engine.State == GameState.GameOver)
            {
                BackToMenu();
                return;
            }
            if (_engine.State == GameState.Playing)
                _engine.Jump();
        }
        private void OnKeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Space)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Space)
            {
                if (_engine.State == GameState.Menu) StartLevel(1);
                else if (_engine.State == GameState.GameOver) BackToMenu();
                else if (_engine.State == GameState.Playing) _engine.Jump();
                else if (_engine.State == GameState.Paused) _engine.State = GameState.Playing;
            }
            else if (e.KeyCode == Keys.R)
            {
                BackToMenu();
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
            _sound.StartBgm();
            SetMenuVisible(false);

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

            DrawBackground(g);
            DrawParallax(g);
           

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
            Color top, bottom;
            if (_engine.Level == 1)
            {
                top = Color.FromArgb(100, 180, 255);
                bottom = Color.FromArgb(210, 240, 255);
            }
            else if (_engine.Level == 2)
            {
                top = Color.FromArgb(255, 120, 60);
                bottom = Color.FromArgb(255, 210, 160);
            }
            else
            {
                top = Color.FromArgb(5, 10, 30);
                bottom = Color.FromArgb(25, 35, 70);
            }

            using (var brush = new LinearGradientBrush(
                new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), top, bottom, 90f))
            {
                g.FillRectangle(brush, 0, 0, ClientSize.Width, ClientSize.Height);
            }

            // Солнце / луна / звёзды
            if (_engine.Level == 1)
            {
                var sun = _assets.Get("sun.png");
                if (sun != null) g.DrawImage(sun, 620, 40, 120, 120);
            }
            else if (_engine.Level == 2)
            {
                // закатное солнце
                using (var glow = new SolidBrush(Color.FromArgb(80, Color.Yellow)))
                    g.FillEllipse(glow, 580, 80, 180, 180);
                using (var sun = new SolidBrush(Color.FromArgb(255, 200, 80)))
                    g.FillEllipse(sun, 620, 120, 100, 100);
            }
            else
            {
                var moon = _assets.Get("moon.png");
                if (moon != null) g.DrawImage(moon, 620, 40, 120, 120);

                var star = _assets.Get("star.png");
                if (star != null)
                {
                    var rnd = new Random(42);
                    for (int i = 0; i < 40; i++)
                    {
                        int x = rnd.Next(ClientSize.Width);
                        int y = rnd.Next(220);
                        int size = rnd.Next(8, 18);
                        g.DrawImage(star, x, y, size, size);
                    }
                }
            }
        }

        private void DrawMenu(Graphics g)
        {
            using (var brush = new SolidBrush(Color.FromArgb(170,0,0,0)))
                g.FillRectangle(brush,0,0,ClientSize.Width,ClientSize.Height);

            using (var shadow = new SolidBrush(Color.FromArgb(120, Color.Black)))
            using (var font = new Font("Segoe UI", 36, FontStyle.Bold))
                g.DrawString("FLAPPY BIRD", font, shadow, 223, 83);

            using (var brush = new SolidBrush(Color.White))
            using (var font = new Font("Segoe UI", 36, FontStyle.Bold))
                g.DrawString("FLAPPY BIRD", font, brush, 220, 80);

            using (var font = new Font("Segoe UI", 12))
            using (var brush = new SolidBrush(Color.FromArgb(220, Color.White)))
                g.DrawString("Рекорд: " + _save.HighScore, font, brush, 360, 145);
            
        }

        private void DrawPaused(Graphics g)
        {
            using (var brush = new SolidBrush(Color.FromArgb(150,0,0,0)))
                g.FillRectangle(brush,0,0,ClientSize.Width, ClientSize.Height);
            using (var font = new Font("Segoe UI", 32, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.White))
                g.DrawString("ПАУЗА", font, brush, 320, 260);
        }

        private void DrawGameOver(Graphics g)
        {
            using (var brush = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
                g.FillRectangle(brush, 0, 0, ClientSize.Width, ClientSize.Height);

            using (var font = new Font("Segoe UI", 32, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.Red))
                g.DrawString("GAME OVER", font, brush, 280, 200);

            using (var font = new Font("Segoe UI", 18))
            using (var brush = new SolidBrush(Color.White))
                g.DrawString($"Счет: {_engine.Score}\nSPACE / клик - в меню", font, brush, 290, 280);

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
            }

            // горы
            float o2 = _engine.ParallaxOffset * 0.35f % 300;
            var mountain = _assets.Get("mountain.png");
            if (mountain != null)   
            {
                for (int i = -1; i < 5; i++)
                    g.DrawImage(mountain, i * 300 - (int)o2, ClientSize.Height - 200, 300, 200);
            }
            else
            {
                using (var brush = new SolidBrush(Color.FromArgb(90, Color.SlateBlue)))
                {
                    for (int i = -1; i < 5; i++)
                    {
                        g.FillPolygon(brush, new[]
                        {
                            new Point(i*300 - (int)o2,ClientSize.Height),
                            new Point(i*300 +150 - (int)o2,ClientSize.Height-180),
                            new Point(i*300 +300 - (int)o2,ClientSize.Height),
                        });
                    }
                }
            }

            // кусты
            float o3 = _engine.ParallaxOffset * 0.6f % 180;
            var bush = _assets.Get("bush.png");
            if (bush != null)
            {
                for (int i = -1; i < 7; i++)
                    g.DrawImage(bush, i * 180 - (int)o3, ClientSize.Height - 120, 180, 120);
            }
            else
            {
                using (var brush = new SolidBrush(Color.FromArgb(120, Color.SeaGreen)))
                {
                    for (int i = -1; i < 7; i++)
                    {
                        g.FillEllipse(brush, i * 180 - (int)o3, ClientSize.Height - 90, 140, 90);
                        g.FillEllipse(brush, i * 180+40 - (int)o3, ClientSize.Height - 70, 120, 70);
                    }
                }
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
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("this.ico")));
            this.Name = "MainForm";
            this.ResumeLayout(false);

        }
    }
}
