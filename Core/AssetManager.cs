using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace Flappy_Bird.Core
{
    /// <summary>
    /// Менеджер текстур: генерирует красивые спрайты с градиентами, бликами и тенями.
    /// </summary>
    public class AssetManager
    {
        private readonly string _assetsDir;
        private readonly Dictionary<string, Bitmap> _cache = new Dictionary<string, Bitmap>();

        /// <summary>Путь к папке ассетов.</summary>
        public string AssetsDir => _assetsDir;

        /// <summary>
        /// Конструктор: создает папку и генерирует текстуры.
        /// </summary>
        public AssetManager()
        {
            _assetsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
            if (!Directory.Exists(_assetsDir))
                Directory.CreateDirectory(_assetsDir);

            GenerateAll();
        }

        /// <summary>
        /// Генерирует все текстуры и сохраняет их в папку Assets.
        /// </summary>
        private void GenerateAll()
        {
            for (int i = 0; i < 3; i++)
                Save($"bird_{i}.png", GenerateBird(i));

            Save("pipe_body.png", GeneratePipeBody());
            Save("pipe_cap.png", GeneratePipeCap());
            Save("pipe_body_night.png", GeneratePipeBodyNight());
            Save("pipe_cap_night.png", GeneratePipeCapNight());
            Save("pipe_body_evening.png", GeneratePipeBodyEvening());
            Save("pipe_cap_evening.png", GeneratePipeCapEvening());

            Save("cloud.png", GenerateCloud());
            Save("cloud_soft.png", GenerateCloudSoft());
            Save("mountain.png", GenerateMountain());
            Save("mountain_far.png", GenerateMountainFar());
            Save("bush.png", GenerateBush());
            Save("bush_dark.png", GenerateBushDark());
            Save("sun.png", GenerateSun());
            Save("moon.png", GenerateMoon());
            Save("star.png", GenerateStar());
            Save("coin.png", GenerateCoin());
            Save("shield.png", GenerateShield());
            Save("small.png", GenerateSmall());
            Save("particle.png", GenerateParticle());
            Save("ground.png", GenerateGround());
            Save("fog.png", GenerateFog());
            Save("snow.png", GenerateSnow());
            Save("spark.png", GenerateSpark());
        }

        /// <summary>
        /// Сохраняет текстуру в файл и кэширует её.
        /// </summary>
        /// <param name="name">Имя файла.</param>
        /// <param name="bmp">Изображение.</param>
        private void Save(string name, Bitmap bmp)
        {
            string path = Path.Combine(_assetsDir, name);
            try
            {
                bmp.Save(path, ImageFormat.Png);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения {name}: {ex.Message}");
            }
            _cache[name] = bmp;
        }

        /// <summary>
        /// Создает иконку окна из спрайта птицы.
        /// </summary>
        /// <returns>Иконка приложения.</returns>
        public Icon GenerateAppIcon()
        {
            var bmp = GenerateBird(1);
            var hIcon = bmp.GetHicon();
            return Icon.FromHandle(hIcon);
        }

        /// <summary>
        /// Получить текстуру по имени.
        /// </summary>
        /// <param name="name">Имя текстуры.</param>
        /// <returns>Bitmap или null, если текстура не найдена.</returns>
        public Bitmap Get(string name)
        {
            if (_cache.TryGetValue(name, out var bmp)) return bmp;

            string path = Path.Combine(_assetsDir, name);
            if (File.Exists(path))
            {
                try
                {
                    var loaded = new Bitmap(path);
                    _cache[name] = loaded;
                    return loaded;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка загрузки {name}: {ex.Message}");
                }
            }
            return null;
        }

        // ---------- Птица ----------

        /// <summary>
        /// Генерирует спрайт птицы (классический жёлтый) для фазы крыла.
        /// </summary>
        /// <param name="wingPhase">Фаза крыла (0-2).</param>
        /// <returns>Bitmap птицы.</returns>
        private Bitmap GenerateBird(int wingPhase)
        {
            var bmp = new Bitmap(96, 96);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var shadow = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
                    g.FillEllipse(shadow, 14, 30, 68, 50);

                using (var body = new LinearGradientBrush(new Rectangle(10, 14, 72, 62),
                    Color.FromArgb(255, 235, 100), Color.FromArgb(255, 140, 30), 90f))
                {
                    g.FillEllipse(body, 12, 18, 68, 56);
                }

                using (var shine = new SolidBrush(Color.FromArgb(120, Color.White)))
                    g.FillEllipse(shine, 26, 24, 28, 16);

                g.FillEllipse(Brushes.White, 54, 28, 22, 22);
                g.FillEllipse(Brushes.Black, 62, 34, 10, 10);
                g.FillEllipse(Brushes.White, 65, 36, 4, 4);

                using (var beak = new LinearGradientBrush(new Rectangle(72, 44, 22, 18),
                    Color.FromArgb(255, 180, 40), Color.FromArgb(220, 100, 0), 90f))
                {
                    g.FillPolygon(beak, new[]
                    {
                        new Point(72, 44), new Point(94, 52), new Point(72, 62)
                    });
                }

                int wingY = wingPhase == 0 ? 40 : wingPhase == 1 ? 26 : 52;
                using (var wing = new LinearGradientBrush(new Rectangle(10, wingY, 40, 26),
                    Color.FromArgb(255, 190, 60), Color.FromArgb(200, 90, 0), 45f))
                {
                    g.FillEllipse(wing, 12, wingY, 42, 28);
                }
                using (var wingEdge = new Pen(Color.FromArgb(180, 120, 40), 2))
                    g.DrawEllipse(wingEdge, 12, wingY, 42, 28);
            }
            return bmp;
        }

        // ---------- Трубы ----------

        /// <summary>Текстура тела трубы для дневного уровня.</summary>
        private Bitmap GeneratePipeBody()
        {
            return GeneratePipeBodyCore(Color.FromArgb(90, 200, 60),
                                        Color.FromArgb(30, 130, 30),
                                        Color.FromArgb(10, 80, 10));
        }

        /// <summary>Текстура тела трубы для вечернего уровня.</summary>
        private Bitmap GeneratePipeBodyEvening()
        {
            return GeneratePipeBodyCore(Color.FromArgb(230, 160, 60),
                                        Color.FromArgb(170, 90, 20),
                                        Color.FromArgb(100, 40, 10));
        }

        /// <summary>Текстура тела трубы для ночного уровня.</summary>
        private Bitmap GeneratePipeBodyNight()
        {
            return GeneratePipeBodyCore(Color.FromArgb(70, 90, 160),
                                        Color.FromArgb(30, 40, 90),
                                        Color.FromArgb(10, 15, 40));
        }

        /// <summary>
        /// Генерирует тело трубы с градиентом, бликом и тенью.
        /// </summary>
        private Bitmap GeneratePipeBodyCore(Color c1, Color c2, Color c3)
        {
            var bmp = new Bitmap(90, 128);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);

                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, 90, 128), c1, c2, 0f))
                {
                    g.FillRectangle(brush, 8, 0, 74, 128);
                }

                using (var hi = new LinearGradientBrush(new Rectangle(14, 0, 14, 128),
                    Color.FromArgb(160, Color.White), Color.FromArgb(0, Color.White), 90f))
                {
                    g.FillRectangle(hi, 14, 0, 14, 128);
                }

                using (var sh = new SolidBrush(Color.FromArgb(90, c3)))
                    g.FillRectangle(sh, 66, 0, 16, 128);

                using (var pen = new Pen(Color.FromArgb(180, c3), 2))
                    g.DrawRectangle(pen, 8, 0, 74, 127);

                using (var line = new Pen(Color.FromArgb(60, Color.Black), 1))
                {
                    for (int y = 20; y < 128; y += 26)
                        g.DrawLine(line, 10, y, 80, y);
                }
            }
            return bmp;
        }

        /// <summary>Текстура крышки трубы для дневного уровня.</summary>
        private Bitmap GeneratePipeCap()
        {
            return GeneratePipeCapCore(Color.FromArgb(110, 220, 70),
                                       Color.FromArgb(40, 150, 40),
                                       Color.FromArgb(10, 80, 10));
        }

        /// <summary>Текстура крышки трубы для вечернего уровня.</summary>
        private Bitmap GeneratePipeCapEvening()
        {
            return GeneratePipeCapCore(Color.FromArgb(250, 190, 80),
                                       Color.FromArgb(190, 110, 30),
                                       Color.FromArgb(100, 40, 10));
        }

        /// <summary>Текстура крышки трубы для ночного уровня.</summary>
        private Bitmap GeneratePipeCapNight()
        {
            return GeneratePipeCapCore(Color.FromArgb(100, 120, 200),
                                       Color.FromArgb(40, 50, 120),
                                       Color.FromArgb(10, 15, 40));
        }

        /// <summary>
        /// Генерирует крышку трубы (без прозрачных полос по краям).
        /// </summary>
        private Bitmap GeneratePipeCapCore(Color c1, Color c2, Color c3)
        {
            var bmp = new Bitmap(104, 32);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(c1);

                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, 104, 32), c1, c2, 90f))
                    g.FillRectangle(brush, 0, 0, 104, 32);

                using (var hi = new SolidBrush(Color.FromArgb(120, Color.White)))
                    g.FillRectangle(hi, 14, 4, 12, 24);

                using (var pen = new Pen(Color.FromArgb(180, c3), 2))
                    g.DrawRectangle(pen, 1, 1, 102, 30);
            }
            return bmp;
        }

        // ---------- Земля ----------

        /// <summary>
        /// Генерирует бесшовную текстуру земли с травой и камешками.
        /// </summary>
        private Bitmap GenerateGround()
        {
            var bmp = new Bitmap(400, 120);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var brush = new LinearGradientBrush(
                    new Rectangle(0, 20, 400, 100),
                    Color.FromArgb(110, 75, 40),
                    Color.FromArgb(60, 40, 20),
                    90f))
                {
                    g.FillRectangle(brush, 0, 20, 400, 100);
                }

                using (var grassTop = new LinearGradientBrush(
                    new Rectangle(0, 0, 400, 40),
                    Color.FromArgb(80, 200, 80),
                    Color.FromArgb(30, 110, 40),
                    90f))
                {
                    var pts = new List<Point> { new Point(0, 40) };
                    for (int x = 0; x <= 400; x += 10)
                    {
                        int y = 20 + (int)(Math.Sin(x * Math.PI * 2 / 400.0 * 3) * 5)
                                   + (int)(Math.Cos(x * Math.PI * 2 / 400.0 * 5) * 3);
                        pts.Add(new Point(x, y));
                    }
                    pts.Add(new Point(400, 40));
                    g.FillPolygon(grassTop, pts.ToArray());
                }

                using (var blade = new Pen(Color.FromArgb(90, 220, 90), 2))
                {
                    for (int i = 0; i < 40; i++)
                    {
                        int x = i * 10 + 5;
                        int baseY = 26 + (int)(Math.Sin(x * Math.PI * 2 / 400.0 * 3) * 4);
                        int h = 6 + (i % 3) * 3;
                        g.DrawLine(blade, x, baseY, x + (i % 2 == 0 ? 2 : -2), baseY - h);
                    }
                }

                var rnd = new Random(7);
                for (int i = 0; i < 30; i++)
                {
                    int x = rnd.Next(5, 395);
                    int y = rnd.Next(50, 110);
                    int r = rnd.Next(2, 5);
                    using (var rock = new SolidBrush(Color.FromArgb(50, Color.Black)))
                        g.FillEllipse(rock, x, y, r, r);
                }
            }
            return bmp;
        }

        // ---------- Туман ----------

        /// <summary>
        /// Генерирует мягкий туман с радиальной прозрачностью.
        /// </summary>
        private Bitmap GenerateFog()
        {
            var bmp = new Bitmap(400, 160);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(20, 40, 360, 100);
                    using (var brush = new PathGradientBrush(path))
                    {
                        brush.CenterColor = Color.FromArgb(50, Color.White);
                        brush.SurroundColors = new[] { Color.FromArgb(0, Color.White) };
                        g.FillPath(brush, path);
                    }
                }
            }
            return bmp;
        }

        // ---------- Горы ----------

        /// <summary>
        /// Генерирует ближнюю гору со снежной вершиной.
        /// </summary>
        private Bitmap GenerateMountain()
        {
            var bmp = new Bitmap(360, 260);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, 360, 260),
                    Color.FromArgb(110, 130, 200), Color.FromArgb(40, 60, 130), 90f))
                {
                    g.FillPolygon(brush, new[]
                    {
                        new Point(0, 260), new Point(180, 20), new Point(360, 260)
                    });
                }

                using (var shade = new SolidBrush(Color.FromArgb(90, 20, 30, 80)))
                {
                    g.FillPolygon(shade, new[]
                    {
                        new Point(180, 20), new Point(360, 260), new Point(190, 260)
                    });
                }

                using (var snow = new LinearGradientBrush(new Rectangle(140, 20, 80, 70),
                    Color.White, Color.FromArgb(200, 220, 255), 90f))
                {
                    g.FillPolygon(snow, new[]
                    {
                        new Point(180, 20), new Point(210, 78), new Point(190, 70),
                        new Point(170, 86), new Point(150, 74)
                    });
                }
            }
            return bmp;
        }

        /// <summary>
        /// Генерирует дальние плавные горы с лёгкой дымкой.
        /// </summary>
        private Bitmap GenerateMountainFar()
        {
            var bmp = new Bitmap(500, 260);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var brush = new LinearGradientBrush(
                    new Rectangle(0, 0, 500, 260),
                    Color.FromArgb(110, 130, 200),
                    Color.FromArgb(50, 70, 140),
                    90f))
                {
                    var pts = new List<Point>
                    {
                        new Point(0, 260),
                        new Point(80, 150),
                        new Point(160, 200),
                        new Point(250, 110),
                        new Point(340, 190),
                        new Point(420, 140),
                        new Point(500, 260)
                    };
                    g.FillPolygon(brush, pts.ToArray());
                }

                using (var haze = new LinearGradientBrush(
                    new Rectangle(0, 0, 500, 100),
                    Color.FromArgb(80, Color.White),
                    Color.FromArgb(0, Color.White),
                    90f))
                {
                    g.FillRectangle(haze, 0, 0, 500, 100);
                }
            }
            return bmp;
        }

        // ---------- Кусты ----------

        /// <summary>Текстура кустов для дневного/вечернего уровня.</summary>
        private Bitmap GenerateBush()
        {
            var bmp = new Bitmap(220, 130);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, 220, 130),
                    Color.FromArgb(80, 180, 80), Color.FromArgb(20, 90, 30), 90f))
                {
                    g.FillEllipse(brush, 12, 46, 80, 80);
                    g.FillEllipse(brush, 70, 22, 96, 104);
                    g.FillEllipse(brush, 132, 54, 74, 72);
                }

                using (var hi = new SolidBrush(Color.FromArgb(70, Color.White)))
                {
                    g.FillEllipse(hi, 90, 34, 40, 26);
                }
            }
            return bmp;
        }

        /// <summary>Текстура кустов для ночного уровня.</summary>
        private Bitmap GenerateBushDark()
        {
            var bmp = new Bitmap(220, 130);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, 220, 130),
                    Color.FromArgb(40, 100, 70), Color.FromArgb(10, 40, 30), 90f))
                {
                    g.FillEllipse(brush, 12, 46, 80, 80);
                    g.FillEllipse(brush, 70, 22, 96, 104);
                    g.FillEllipse(brush, 132, 54, 74, 72);
                }
            }
            return bmp;
        }

        // ---------- Облака ----------

        /// <summary>Генерирует основное облако с тенью.</summary>
        private Bitmap GenerateCloud()
        {
            var bmp = new Bitmap(240, 120);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var shadow = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                {
                    g.FillEllipse(shadow, 28, 56, 74, 46);
                    g.FillEllipse(shadow, 70, 32, 96, 66);
                    g.FillEllipse(shadow, 130, 56, 78, 46);
                }

                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, 240, 120),
                    Color.FromArgb(255, 255, 255), Color.FromArgb(220, 230, 240), 90f))
                {
                    g.FillEllipse(brush, 24, 48, 76, 50);
                    g.FillEllipse(brush, 66, 22, 100, 72);
                    g.FillEllipse(brush, 126, 48, 82, 50);
                    g.FillEllipse(brush, 80, 58, 80, 44);
                }
            }
            return bmp;
        }

        /// <summary>Генерирует полупрозрачное облако для дальнего плана.</summary>
        private Bitmap GenerateCloudSoft()
        {
            var bmp = new Bitmap(240, 110);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var brush = new SolidBrush(Color.FromArgb(140, Color.White)))
                {
                    g.FillEllipse(brush, 20, 40, 70, 42);
                    g.FillEllipse(brush, 70, 20, 90, 60);
                    g.FillEllipse(brush, 120, 40, 70, 42);
                }
            }
            return bmp;
        }

        // ---------- Солнце / Луна / Звезда ----------

        /// <summary>Генерирует солнце с ореолом.</summary>
        private Bitmap GenerateSun()
        {
            var bmp = new Bitmap(160, 160);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                for (int i = 0; i < 5; i++)
                {
                    int alpha = 40 - i * 8;
                    using (var glow = new SolidBrush(Color.FromArgb(alpha, Color.Yellow)))
                        g.FillEllipse(glow, 10 + i * 14, 10 + i * 14, 140 - i * 28, 140 - i * 28);
                }

                using (var sun = new LinearGradientBrush(new Rectangle(40, 40, 80, 80),
                    Color.FromArgb(255, 240, 120), Color.FromArgb(255, 180, 40), 45f))
                {
                    g.FillEllipse(sun, 40, 40, 80, 80);
                }
            }
            return bmp;
        }

        /// <summary>Генерирует луну с кратерами.</summary>
        private Bitmap GenerateMoon()
        {
            var bmp = new Bitmap(160, 160);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var glow = new SolidBrush(Color.FromArgb(60, Color.LightYellow)))
                    g.FillEllipse(glow, 4, 4, 152, 152);

                using (var moon = new LinearGradientBrush(new Rectangle(36, 36, 88, 88),
                    Color.FromArgb(250, 250, 230), Color.FromArgb(200, 200, 180), 90f))
                {
                    g.FillEllipse(moon, 36, 36, 88, 88);
                }

                using (var crater = new SolidBrush(Color.FromArgb(180, 190, 170)))
                {
                    g.FillEllipse(crater, 58, 58, 20, 20);
                    g.FillEllipse(crater, 84, 78, 14, 14);
                    g.FillEllipse(crater, 68, 96, 12, 12);
                    g.FillEllipse(crater, 96, 58, 10, 10);
                }
            }
            return bmp;
        }

        /// <summary>Генерирует звезду.</summary>
        private Bitmap GenerateStar()
        {
            var bmp = new Bitmap(24, 24);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var brush = new SolidBrush(Color.White))
                {
                    g.FillPolygon(brush, new[]
                    {
                        new Point(12, 0), new Point(15, 9), new Point(24, 12),
                        new Point(15, 15), new Point(12, 24), new Point(9, 15),
                        new Point(0, 12), new Point(9, 9)
                    });
                }
            }
            return bmp;
        }

        // ---------- Бонусы ----------

        /// <summary>Генерирует монету.</summary>
        private Bitmap GenerateCoin()
        {
            var bmp = new Bitmap(36, 36);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, 36, 36),
                    Color.FromArgb(255, 230, 90), Color.FromArgb(200, 140, 0), 45f))
                {
                    g.FillEllipse(brush, 2, 2, 32, 32);
                }

                using (var pen = new Pen(Color.FromArgb(150, 100, 0), 2))
                    g.DrawEllipse(pen, 2, 2, 32, 32);

                using (var shine = new SolidBrush(Color.FromArgb(180, Color.White)))
                    g.FillEllipse(shine, 10, 7, 9, 13);

                using (var inner = new Pen(Color.FromArgb(120, 90, 0), 1))
                    g.DrawEllipse(inner, 8, 8, 20, 20);
            }
            return bmp;
        }

        /// <summary>Генерирует бонус-щит.</summary>
        private Bitmap GenerateShield()
        {
            var bmp = new Bitmap(36, 36);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var glow = new SolidBrush(Color.FromArgb(80, Color.Cyan)))
                    g.FillEllipse(glow, 0, 0, 36, 36);

                using (var brush = new SolidBrush(Color.FromArgb(80, 220, 255)))
                    g.FillEllipse(brush, 4, 4, 28, 28);

                using (var pen = new Pen(Color.DeepSkyBlue, 2))
                    g.DrawEllipse(pen, 4, 4, 28, 28);

                using (var shine = new SolidBrush(Color.FromArgb(200, Color.White)))
                    g.FillEllipse(shine, 10, 8, 8, 11);
            }
            return bmp;
        }

        /// <summary>Генерирует бонус уменьшения птицы.</summary>
        private Bitmap GenerateSmall()
        {
            var bmp = new Bitmap(36, 36);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var brush = new SolidBrush(Color.FromArgb(220, 80, 220)))
                    g.FillEllipse(brush, 4, 4, 28, 28);

                using (var pen = new Pen(Color.White, 3))
                {
                    g.DrawLine(pen, 18, 8, 18, 28);
                    g.DrawLine(pen, 8, 18, 28, 18);
                }
            }
            return bmp;
        }

        /// <summary>Генерирует частицу.</summary>
        private Bitmap GenerateParticle()
        {
            var bmp = new Bitmap(12, 12);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var brush = new SolidBrush(Color.White))
                    g.FillEllipse(brush, 2, 2, 8, 8);
            }
            return bmp;
        }

        /// <summary>Генерирует снежинку.</summary>
        private Bitmap GenerateSnow()
        {
            var bmp = new Bitmap(8, 8);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var brush = new SolidBrush(Color.FromArgb(220, Color.White)))
                    g.FillEllipse(brush, 1, 1, 6, 6);
            }
            return bmp;
        }

        /// <summary>Генерирует искру.</summary>
        private Bitmap GenerateSpark()
        {
            var bmp = new Bitmap(12, 12);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var brush = new SolidBrush(Color.FromArgb(255, 255, 200)))
                    g.FillEllipse(brush, 4, 4, 4, 4);
                using (var glow = new SolidBrush(Color.FromArgb(80, Color.Yellow)))
                    g.FillEllipse(glow, 0, 0, 12, 12);
            }
            return bmp;
        }

        // ---------- Скины ----------

        /// <summary>Названия скинов (вдохновлены кино).</summary>
        private static readonly string[] SkinNames =
{
    // Обычные (0-9)
    "Классика",
    "Железный",
    "Тёмный рыцарь",
    "Криптонианец",
    "Зелёный лучник",
    "Алый паук",
    "Золотой бог",
    "Ледяной титан",
    "Огненный демон",
    "Теневой ниндзя",
    // Лимитированные / редкие (10-19)
    "Призрачный",
    "Неоновый",
    "Космический",
    "Золотой призрак",
    "Кровавый дракон",
    "Кибер-ниндзя",
    "Ангел",
    "Демон бездны",
    "Радужный",
    "Бесконечность"
};

        private static readonly Color[][] SkinColors =
        {
    new[] { Color.FromArgb(255, 220, 60),  Color.FromArgb(255, 140, 30) }, // 0 Классика
    new[] { Color.FromArgb(200, 40, 40),   Color.FromArgb(255, 210, 60) }, // 1 Железный
    new[] { Color.FromArgb(40, 45, 60),    Color.FromArgb(20, 20, 30) },   // 2 Тёмный рыцарь
    new[] { Color.FromArgb(40, 90, 200),   Color.FromArgb(200, 30, 30) },  // 3 Криптонианец
    new[] { Color.FromArgb(40, 160, 70),   Color.FromArgb(20, 90, 40) },   // 4 Зелёный лучник
    new[] { Color.FromArgb(200, 30, 40),   Color.FromArgb(40, 60, 160) },  // 5 Алый паук
    new[] { Color.FromArgb(255, 200, 40),  Color.FromArgb(200, 140, 0) },  // 6 Золотой бог
    new[] { Color.FromArgb(150, 220, 255), Color.FromArgb(60, 130, 200) }, // 7 Ледяной титан
    new[] { Color.FromArgb(255, 100, 40),  Color.FromArgb(180, 30, 0) },   // 8 Огненный демон
    new[] { Color.FromArgb(70, 70, 100),   Color.FromArgb(20, 20, 40) },   // 9 Теневой ниндзя

    new[] { Color.FromArgb(220, 240, 255), Color.FromArgb(120, 180, 220) }, // 10 Призрачный
    new[] { Color.FromArgb(80, 255, 220),  Color.FromArgb(255, 80, 220) },  // 11 Неоновый
    new[] { Color.FromArgb(40, 20, 90),    Color.FromArgb(255, 200, 80) },  // 12 Космический
    new[] { Color.FromArgb(255, 220, 80),  Color.FromArgb(180, 120, 20) },  // 13 Золотой призрак
    new[] { Color.FromArgb(180, 20, 20),   Color.FromArgb(80, 0, 0) },      // 14 Кровавый дракон
    new[] { Color.FromArgb(40, 220, 200),  Color.FromArgb(20, 60, 80) },    // 15 Кибер-ниндзя
    new[] { Color.FromArgb(255, 250, 220), Color.FromArgb(255, 220, 160) }, // 16 Ангел
    new[] { Color.FromArgb(60, 0, 80),     Color.FromArgb(20, 0, 30) },     // 17 Демон бездны
    new[] { Color.FromArgb(255, 100, 200), Color.FromArgb(80, 200, 255) },  // 18 Радужный
    new[] { Color.FromArgb(10, 10, 30),    Color.FromArgb(255, 255, 255) }  // 19 Бесконечность
};



        /// <summary>Количество скинов.</summary>
        public int SkinCount => SkinColors.Length;

        /// <summary>
        /// Возвращает имя скина по индексу.
        /// </summary>
        /// <param name="index">Индекс скина.</param>
        /// <returns>Название скина.</returns>
        public string GetSkinName(int index)
        {
            if (index < 0 || index >= SkinNames.Length) return "Скин";
            return SkinNames[index];
        }

        /// <summary>
        /// Возвращает цену скина в монетах.
        /// </summary>
        /// <param name="index">Индекс скина.</param>
        /// <returns>Цена скина (0 — бесплатный).</returns>
        public static int GetSkinPrice(int index)
        {
            if (index == 0) return 0;
            if (index >= 10) return -1; // только из кейса
            return 20 + index * 15;
        }

        /// <summary>
        /// Генерирует уникальную модель птицы под скин и фазу крыла.
        /// </summary>
        /// <param name="skinIndex">Индекс скина (0-9).</param>
        /// <param name="wingPhase">Фаза крыла (0-2).</param>
        /// <returns>Bitmap с уникальным персонажем.</returns>
        public Bitmap GenerateBirdForSkin(int skinIndex, int wingPhase)
        {
            if (skinIndex < 0 || skinIndex >= SkinColors.Length) skinIndex = 0;
            var main = SkinColors[skinIndex][0];
            var accent = SkinColors[skinIndex][1];

            string key = $"bird_skin{skinIndex}_{wingPhase}.png";
            if (_cache.TryGetValue(key, out var cached)) return cached;

            var bmp = new Bitmap(128, 128);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                switch (skinIndex)
                {
                    case 0: DrawClassicBird(g, wingPhase, main, accent); break;
                    case 1: DrawIronBird(g, wingPhase, main, accent); break;
                    case 2: DrawDarkKnightBird(g, wingPhase, main, accent); break;
                    case 3: DrawKryptonianBird(g, wingPhase, main, accent); break;
                    case 4: DrawGreenArcherBird(g, wingPhase, main, accent); break;
                    case 5: DrawSpiderBird(g, wingPhase, main, accent); break;
                    case 6: DrawGoldenGodBird(g, wingPhase, main, accent); break;
                    case 7: DrawIceTitanBird(g, wingPhase, main, accent); break;
                    case 8: DrawFireDemonBird(g, wingPhase, main, accent); break;
                    case 9: DrawShadowNinjaBird(g, wingPhase, main, accent); break;
                    case 10: DrawGhostBird(g, wingPhase, main, accent); break;
                    case 11: DrawNeonBird(g, wingPhase, main, accent); break;
                    case 12: DrawSpaceBird(g, wingPhase, main, accent); break;
                    case 13: DrawGoldGhostBird(g, wingPhase, main, accent); break;
                    case 14: DrawDragonBird(g, wingPhase, main, accent); break;
                    case 15: DrawCyberBird(g, wingPhase, main, accent); break;
                    case 16: DrawAngelBird(g, wingPhase, main, accent); break;
                    case 17: DrawAbyssBird(g, wingPhase, main, accent); break;
                    case 18: DrawRainbowBird(g, wingPhase, main, accent); break;
                    case 19: DrawInfinityBird(g, wingPhase, main, accent); break;
                }
            }

            _cache[key] = bmp;
            return bmp;
        }

        // --- УНИКАЛЬНЫЕ МОДЕЛЬКИ СКИНОВ (128x128) ---

        private void DrawClassicBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            DrawBaseBody(g, main, accent);
            DrawBaseEye(g, 78, 44);
            DrawBaseBeak(g, 88, 58, main, accent);
            DrawBaseWing(g, wingPhase, main, accent);
        }

        private void DrawGhostBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            using (var glow = new SolidBrush(Color.FromArgb(90, main)))
                g.FillEllipse(glow, 18, 22, 92, 84);
            DrawBaseBody(g, main, accent);
            DrawBaseEye(g, 78, 44);
            DrawBaseBeak(g, 88, 58, main, accent);
            DrawBaseWing(g, wingPhase, main, accent);
        }

        private void DrawNeonBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            using (var glow = new SolidBrush(Color.FromArgb(100, main)))
                g.FillEllipse(glow, 14, 18, 100, 90);
            DrawBaseBody(g, main, accent);
            DrawBaseEye(g, 78, 44);
            DrawBaseBeak(g, 88, 58, main, accent);
            DrawBaseWing(g, wingPhase, main, accent);
            using (var pen = new Pen(accent, 3))
                g.DrawEllipse(pen, 24, 30, 76, 64);
        }

        private void DrawSpaceBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            DrawBaseBody(g, main, accent);
            using (var star = new SolidBrush(Color.White))
            {
                g.FillEllipse(star, 34, 40, 4, 4);
                g.FillEllipse(star, 50, 70, 3, 3);
                g.FillEllipse(star, 70, 34, 3, 3);
            }
            DrawBaseEye(g, 78, 44);
            DrawBaseBeak(g, 88, 58, main, accent);
            DrawBaseWing(g, wingPhase, main, accent);
        }

        private void DrawGoldGhostBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            using (var glow = new SolidBrush(Color.FromArgb(100, Color.Gold)))
                g.FillEllipse(glow, 12, 16, 104, 92);
            DrawBaseBody(g, main, accent);
            DrawBaseEye(g, 78, 44);
            DrawBaseBeak(g, 88, 58, main, accent);
            DrawBaseWing(g, wingPhase, main, accent);
            using (var shine = new SolidBrush(Color.FromArgb(120, Color.White)))
                g.FillEllipse(shine, 40, 38, 26, 12);
        }

        private void DrawDragonBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            using (var horn = new SolidBrush(Color.FromArgb(90, 0, 0)))
            {
                g.FillPolygon(horn, new[] { new Point(36, 32), new Point(22, 6), new Point(50, 22) });
                g.FillPolygon(horn, new[] { new Point(78, 32), new Point(92, 6), new Point(64, 22) });
            }
            DrawBaseBody(g, main, accent);
            DrawBaseEye(g, 78, 44);
            DrawBaseWing(g, wingPhase, main, accent);
        }

        private void DrawCyberBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            DrawBaseBody(g, main, accent);
            using (var visor = new SolidBrush(Color.FromArgb(220, 10, 10, 20)))
                g.FillRectangle(visor, 64, 44, 36, 14);
            using (var glow = new SolidBrush(Color.FromArgb(255, 0, 255, 255)))
                g.FillRectangle(glow, 68, 47, 28, 8);
            DrawBaseWing(g, wingPhase, main, accent);
        }

        private void DrawAngelBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            using (var halo = new SolidBrush(Color.FromArgb(200, 255, 240, 180)))
                g.FillEllipse(halo, 40, 6, 48, 14);
            DrawBaseBody(g, main, accent);
            DrawBaseEye(g, 78, 44);
            DrawBaseBeak(g, 88, 58, main, accent);
            DrawBaseWing(g, wingPhase, main, Color.White);
        }

        private void DrawAbyssBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            using (var shadow = new SolidBrush(Color.FromArgb(100, Color.Black)))
                g.FillEllipse(shadow, 14, 18, 100, 90);
            DrawBaseBody(g, main, accent);
            using (var eye = new SolidBrush(Color.FromArgb(255, 80, 0)))
            {
                g.FillEllipse(eye, 74, 42, 12, 12);
                g.FillEllipse(eye, 92, 42, 10, 10);
            }
            DrawBaseWing(g, wingPhase, main, accent);
        }

        private void DrawRainbowBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(24, 30, 76, 64);
                using (var rainbow = new LinearGradientBrush(new Rectangle(24, 30, 76, 64),
                    Color.Red, Color.Violet, 45f))
                {
                    g.FillPath(rainbow, path);
                }
            }
            DrawBaseEye(g, 78, 44);
            DrawBaseBeak(g, 88, 58, main, accent);
            DrawBaseWing(g, wingPhase, main, accent);
        }

        private void DrawInfinityBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            using (var glow = new SolidBrush(Color.FromArgb(120, Color.White)))
                g.FillEllipse(glow, 14, 18, 100, 90);
            DrawBaseBody(g, main, accent);
            using (var inf = new Pen(Color.White, 3))
            {
                g.DrawArc(inf, 36, 44, 20, 28, 0, 360);
                g.DrawArc(inf, 56, 44, 20, 28, 0, 360);
            }
            DrawBaseEye(g, 78, 44);
            DrawBaseWing(g, wingPhase, main, accent);
        }

        private void DrawIronBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            // Металлическое тело (более квадратное)
            using (var body = new LinearGradientBrush(new Rectangle(24, 28, 76, 68), main, accent, 45f))
                g.FillEllipse(body, 24, 30, 76, 64);

            // Металлический блик
            using (var shine = new SolidBrush(Color.FromArgb(80, Color.White)))
                g.FillEllipse(shine, 36, 38, 30, 14);

            // Визор
            using (var visor = new SolidBrush(Color.FromArgb(220, 20, 20, 30)))
                g.FillRectangle(visor, 62, 44, 36, 14);
            using (var glow = new SolidBrush(Color.FromArgb(255, 245, 180)))
                g.FillRectangle(glow, 66, 47, 28, 8);

            // Реактор
            using (var reactor = new SolidBrush(Color.FromArgb(230, 255, 230, 150)))
                g.FillEllipse(reactor, 44, 66, 18, 18);
            using (var core = new SolidBrush(Color.White))
                g.FillEllipse(core, 50, 72, 6, 6);

            // Броневые линии
            using (var line = new Pen(Color.FromArgb(160, 20, 20, 30), 2))
            {
                g.DrawArc(line, 30, 36, 64, 52, 200, 140);
                g.DrawLine(line, 30, 60, 94, 60);
            }

            DrawBaseWing(g, wingPhase, accent, main);
        }

        private void DrawDarkKnightBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            // Уши-рога (сзади)
            using (var ear = new SolidBrush(accent))
            {
                g.FillPolygon(ear, new[] { new Point(36, 34), new Point(42, 8), new Point(52, 30) });
                g.FillPolygon(ear, new[] { new Point(70, 30), new Point(80, 8), new Point(86, 34) });
            }

            // Тело-силуэт
            using (var body = new LinearGradientBrush(new Rectangle(24, 28, 76, 64), main, accent, 90f))
                g.FillEllipse(body, 24, 30, 76, 64);

            // Плащ
            using (var cape = new SolidBrush(Color.FromArgb(180, 10, 10, 20)))
                g.FillPolygon(cape, new[] { new Point(16, 56), new Point(28, 94), new Point(50, 80) });

            // Глаза-щели
            using (var eye = new SolidBrush(Color.White))
            {
                g.FillRectangle(eye, 64, 50, 14, 5);
                g.FillRectangle(eye, 84, 50, 10, 5);
            }

            DrawBaseWing(g, wingPhase, accent, main);
        }

        private void DrawKryptonianBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            // Красный плащ сзади
            using (var cape = new SolidBrush(Color.FromArgb(220, accent)))
                g.FillPolygon(cape, new[] { new Point(20, 40), new Point(10, 98), new Point(38, 86) });

            // Синее тело
            using (var body = new LinearGradientBrush(new Rectangle(24, 28, 76, 64), main, Color.FromArgb(20, 60, 150), 90f))
                g.FillEllipse(body, 24, 30, 76, 64);

            // Эмблема
            using (var shield = new SolidBrush(Color.FromArgb(255, 220, 60)))
                g.FillPolygon(shield, new[] { new Point(54, 56), new Point(64, 44), new Point(74, 56), new Point(64, 76) });
            using (var s = new Pen(main, 2))
            {
                g.DrawLine(s, 64, 52, 64, 68);
                g.DrawLine(s, 56, 60, 72, 60);
            }

            DrawBaseEye(g, 78, 44);
            DrawBaseWing(g, wingPhase, main, Color.FromArgb(20, 60, 150));
        }

        private void DrawGreenArcherBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            // Капюшон
            using (var hood = new SolidBrush(Color.FromArgb(220, 25, 90, 35)))
                g.FillPolygon(hood, new[] { new Point(22, 46), new Point(48, 10), new Point(90, 32), new Point(86, 78), new Point(28, 78) });

            // Лицо
            using (var face = new LinearGradientBrush(new Rectangle(30, 32, 60, 48), main, accent, 90f))
                g.FillEllipse(face, 34, 36, 56, 44);

            // Маска
            using (var mask = new SolidBrush(Color.FromArgb(220, 15, 25, 15)))
                g.FillRectangle(mask, 60, 46, 30, 10);

            // Глаз
            using (var eye = new SolidBrush(Color.White))
                g.FillEllipse(eye, 70, 48, 10, 6);

            // Лук за спиной
            using (var bow = new Pen(Color.FromArgb(200, 120, 80), 3))
            {
                g.DrawArc(bow, 6, 20, 40, 70, 90, 180);
                g.DrawLine(bow, 26, 28, 26, 78);
            }

            DrawBaseWing(g, wingPhase, accent, main);
        }

        private void DrawSpiderBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            // Тело
            using (var body = new LinearGradientBrush(new Rectangle(24, 28, 76, 64), main, accent, 90f))
                g.FillEllipse(body, 24, 30, 76, 64);

            // Большие линзы
            using (var lens = new SolidBrush(Color.White))
            {
                g.FillEllipse(lens, 48, 34, 28, 24);
                g.FillEllipse(lens, 80, 34, 22, 22);
            }
            using (var rim = new Pen(Color.FromArgb(200, 180, 20, 20), 2))
            {
                g.DrawEllipse(rim, 48, 34, 28, 24);
                g.DrawEllipse(rim, 80, 34, 22, 22);
            }

            // Паутина на груди
            using (var web = new Pen(Color.FromArgb(180, Color.White), 1))
            {
                g.DrawLine(web, 36, 70, 56, 48);
                g.DrawLine(web, 56, 70, 36, 48);
                g.DrawLine(web, 46, 40, 46, 86);
            }

            DrawBaseWing(g, wingPhase, accent, main);
        }

        private void DrawGoldenGodBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            // Сияние
            using (var glow = new SolidBrush(Color.FromArgb(70, 255, 240, 150)))
                g.FillEllipse(glow, 8, 14, 112, 100);

            // Тело
            using (var body = new LinearGradientBrush(new Rectangle(24, 28, 76, 64), main, accent, 45f))
                g.FillEllipse(body, 24, 30, 76, 64);

            // Корона
            using (var crown = new SolidBrush(Color.FromArgb(255, 240, 100)))
            {
                g.FillPolygon(crown, new[]
                {
            new Point(40, 34), new Point(46, 12), new Point(56, 26),
            new Point(66, 10), new Point(76, 24), new Point(84, 32)
        });
            }

            DrawBaseEye(g, 78, 44);
            DrawBaseWing(g, wingPhase, main, Color.White);
        }

        private void DrawIceTitanBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            // Ледяные шипы
            using (var ice = new LinearGradientBrush(new Rectangle(0, 16, 48, 60), main, Color.White, 45f))
            {
                g.FillPolygon(ice, new[] { new Point(18, 50), new Point(6, 16), new Point(34, 36) });
                g.FillPolygon(ice, new[] { new Point(30, 36), new Point(22, 4), new Point(46, 28) });
            }

            // Тело
            using (var body = new LinearGradientBrush(new Rectangle(24, 28, 76, 64), main, accent, 90f))
                g.FillEllipse(body, 24, 30, 76, 64);

            // Кристаллы
            using (var crystal = new Pen(Color.FromArgb(220, Color.White), 2))
            {
                g.DrawPolygon(crystal, new[]
                {
            new Point(36, 56), new Point(48, 42), new Point(64, 50),
            new Point(56, 72), new Point(38, 68)
        });
            }

            DrawBaseEye(g, 78, 44);
            DrawBaseWing(g, wingPhase, Color.FromArgb(200, 240, 255), main);
        }

        private void DrawFireDemonBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            // Рога
            using (var horn = new SolidBrush(Color.FromArgb(130, 40, 20)))
            {
                g.FillPolygon(horn, new[] { new Point(38, 32), new Point(26, 4), new Point(52, 22) });
                g.FillPolygon(horn, new[] { new Point(76, 32), new Point(88, 4), new Point(64, 22) });
            }

            // Тело
            using (var body = new LinearGradientBrush(new Rectangle(24, 28, 76, 64), main, accent, 90f))
                g.FillEllipse(body, 24, 30, 76, 64);

            // Пламя
            using (var flame = new SolidBrush(Color.FromArgb(220, 255, 200, 50)))
            {
                g.FillPolygon(flame, new[]
                {
            new Point(34, 94), new Point(44, 74), new Point(54, 90),
            new Point(64, 72), new Point(76, 88), new Point(82, 94)
        });
            }

            // Злой глаз
            using (var eye = new SolidBrush(Color.FromArgb(255, 255, 200, 0)))
                g.FillPolygon(eye, new[] { new Point(70, 44), new Point(84, 40), new Point(78, 52) });

            DrawBaseWing(g, wingPhase, main, Color.Yellow);
        }

        private void DrawShadowNinjaBird(Graphics g, int wingPhase, Color main, Color accent)
        {
            // Капюшон
            using (var hood = new SolidBrush(Color.FromArgb(230, 15, 15, 25)))
                g.FillEllipse(hood, 20, 26, 80, 70);

            // Лицо-прорезь
            using (var face = new SolidBrush(Color.FromArgb(80, 80, 110)))
                g.FillEllipse(face, 60, 42, 42, 24);

            // Повязка
            using (var band = new SolidBrush(Color.FromArgb(220, 200, 30, 30)))
                g.FillRectangle(band, 58, 48, 46, 10);

            // Глаз
            using (var eye = new SolidBrush(Color.White))
                g.FillEllipse(eye, 74, 51, 10, 6);

            // Меч за спиной
            using (var sword = new Pen(Color.FromArgb(220, 180, 180, 200), 4))
            {
                g.DrawLine(sword, 26, 86, 10, 26);
                g.DrawLine(sword, 14, 54, 26, 58);
            }

            DrawBaseWing(g, wingPhase, accent, main);
        }

        // --- БАЗОВЫЕ ЭЛЕМЕНТЫ ---

        private void DrawBaseBody(Graphics g, Color main, Color accent)
        {
            using (var body = new LinearGradientBrush(new Rectangle(24, 28, 76, 64), main, accent, 90f))
                g.FillEllipse(body, 24, 30, 76, 64);

            using (var shine = new SolidBrush(Color.FromArgb(120, Color.White)))
                g.FillEllipse(shine, 40, 38, 30, 16);
        }

        private void DrawBaseEye(Graphics g, int x, int y)
        {
            g.FillEllipse(Brushes.White, x, y, 22, 22);
            g.FillEllipse(Brushes.Black, x + 8, y + 6, 10, 10);
            g.FillEllipse(Brushes.White, x + 11, y + 8, 4, 4);
        }

        private void DrawBaseBeak(Graphics g, int x, int y, Color main, Color accent)
        {
            using (var beak = new LinearGradientBrush(new Rectangle(x, y, 22, 18), main, accent, 90f))
                g.FillPolygon(beak, new[] { new Point(x, y), new Point(x + 22, y + 8), new Point(x, y + 18) });
        }

        private void DrawBaseWing(Graphics g, int wingPhase, Color main, Color accent)
        {
            int wingY = wingPhase == 0 ? 54 : wingPhase == 1 ? 38 : 70;
            using (var wing = new LinearGradientBrush(new Rectangle(16, wingY, 54, 34), main, accent, 45f))
                g.FillEllipse(wing, 16, wingY, 54, 34);
            using (var edge = new Pen(Color.FromArgb(180, accent), 2))
                g.DrawEllipse(edge, 16, wingY, 54, 34);
        }
    }
}