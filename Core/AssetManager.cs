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

        /// <summary>Конструктор: создает папку и генерирует текстуры.</summary>
        public AssetManager()
        {
            _assetsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
            if (!Directory.Exists(_assetsDir))
                Directory.CreateDirectory(_assetsDir);

            GenerateAll();
        }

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
            Save("grass.png", GenerateGrass());
            Save("fog.png", GenerateFog());
            Save("snow.png", GenerateSnow());
            Save("spark.png", GenerateSpark());
        }

        private void Save(string name, Bitmap bmp)
        {
            string path = Path.Combine(_assetsDir, name);
            try { bmp.Save(path, ImageFormat.Png); } catch { }
            _cache[name] = bmp;
        }

        /// <summary>
        /// Создает иконку окна из спрайта птицы.
        /// </summary>
        public Icon GenerateAppIcon()
        {
            var bmp = GenerateBird(1);
            var hIcon = bmp.GetHicon();
            return Icon.FromHandle(hIcon);
        }
        /// <summary>Получить текстуру по имени.</summary>
        public Bitmap Get(string name)
        {
            if (_cache.TryGetValue(name, out var bmp)) return bmp;
            string path = Path.Combine(_assetsDir, name);
            if (File.Exists(path))
            {
                var loaded = new Bitmap(path);
                _cache[name] = loaded;
                return loaded;
            }
            return null;
        }

        // ---------- Птица ----------
        private Bitmap GenerateBird(int wingPhase)
        {
            var bmp = new Bitmap(96, 96);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Тень
                using (var shadow = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
                    g.FillEllipse(shadow, 14, 30, 68, 50);

                // Тело (радиальный градиент)
                using (var body = new LinearGradientBrush(new Rectangle(10, 14, 72, 62),
                    Color.FromArgb(255, 235, 100), Color.FromArgb(255, 140, 30), 90f))
                {
                    g.FillEllipse(body, 12, 18, 68, 56);
                }

                // Блик
                using (var shine = new SolidBrush(Color.FromArgb(120, Color.White)))
                    g.FillEllipse(shine, 26, 24, 28, 16);

                // Глаз
                g.FillEllipse(Brushes.White, 54, 28, 22, 22);
                g.FillEllipse(Brushes.Black, 62, 34, 10, 10);
                g.FillEllipse(Brushes.White, 65, 36, 4, 4);

                // Клюв
                using (var beak = new LinearGradientBrush(new Rectangle(72, 44, 22, 18),
                    Color.FromArgb(255, 180, 40), Color.FromArgb(220, 100, 0), 90f))
                {
                    g.FillPolygon(beak, new[]
                    {
                        new Point(72, 44), new Point(94, 52), new Point(72, 62)
                    });
                }

                // Крыло (фаза)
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
        private Bitmap GeneratePipeBody()
        {
            return GeneratePipeBodyCore(Color.FromArgb(90, 200, 60),
                                        Color.FromArgb(30, 130, 30),
                                        Color.FromArgb(10, 80, 10));
        }

        private Bitmap GeneratePipeBodyEvening()
        {
            return GeneratePipeBodyCore(Color.FromArgb(230, 160, 60),
                                        Color.FromArgb(170, 90, 20),
                                        Color.FromArgb(100, 40, 10));
        }

        private Bitmap GeneratePipeBodyNight()
        {
            return GeneratePipeBodyCore(Color.FromArgb(70, 90, 160),
                                        Color.FromArgb(30, 40, 90),
                                        Color.FromArgb(10, 15, 40));
        }

        private Bitmap GeneratePipeBodyCore(Color c1, Color c2, Color c3)
        {
            var bmp = new Bitmap(90, 128);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);

                // Основной градиент
                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, 90, 128), c1, c2, 0f))
                {
                    g.FillRectangle(brush, 8, 0, 74, 128);
                }

                // Блик слева
                using (var hi = new LinearGradientBrush(new Rectangle(14, 0, 14, 128),
                    Color.FromArgb(160, Color.White), Color.FromArgb(0, Color.White), 90f))
                {
                    g.FillRectangle(hi, 14, 0, 14, 128);
                }

                // Тень справа
                using (var sh = new SolidBrush(Color.FromArgb(90, c3)))
                    g.FillRectangle(sh, 66, 0, 16, 128);

                // Контур
                using (var pen = new Pen(Color.FromArgb(180, c3), 2))
                    g.DrawRectangle(pen, 8, 0, 74, 127);

                // Горизонтальные насечки
                using (var line = new Pen(Color.FromArgb(60, Color.Black), 1))
                {
                    for (int y = 20; y < 128; y += 26)
                        g.DrawLine(line, 10, y, 80, y);
                }
            }
            return bmp;
        }

        private Bitmap GenerateGround()
        {
            var bmp = new Bitmap(400, 120);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Земля с градиентом
                using (var brush = new LinearGradientBrush(
                    new Rectangle(0, 20, 400, 100),
                    Color.FromArgb(110, 75, 40),
                    Color.FromArgb(60, 40, 20),
                    90f))
                {
                    g.FillRectangle(brush, 0, 20, 400, 100);
                }

                // Трава (верхняя кромка) — синусоида, но без обрыва на краях
                using (var grassTop = new LinearGradientBrush(
                    new Rectangle(0, 0, 400, 40),
                    Color.FromArgb(80, 200, 80),
                    Color.FromArgb(30, 110, 40),
                    90f))
                {
                    var pts = new List<Point>();
                    pts.Add(new Point(0, 40));
                    for (int x = 0; x <= 400; x += 10)
                    {
                        // Период 400, чтобы на стыке было одинаково
                        int y = 20 + (int)(Math.Sin(x * Math.PI * 2 / 400.0 * 3) * 5)
                                   + (int)(Math.Cos(x * Math.PI * 2 / 400.0 * 5) * 3);
                        pts.Add(new Point(x, y));
                    }
                    pts.Add(new Point(400, 40));
                    g.FillPolygon(grassTop, pts.ToArray());
                }

                // Травинки (редкие, по всей ширине, без резких выбросов)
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

                // Камешки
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

        /// <summary>Названия скинов (вдохновлены кино).</summary>
        private static readonly string[] SkinNames =
        {
    "Классика",
    "Железный",
    "Тёмный рыцарь",
    "Криптонианец",
    "Зелёный лучник",
    "Алый паук",
    "Золотой бог",
    "Ледяной титан",
    "Огненный демон",
    "Теневой ниндзя"
};

        /// <summary>Цвета скинов: основной и акцент.</summary>
        private static readonly Color[][] SkinColors =
        {
    new[] { Color.FromArgb(255, 220, 60),  Color.FromArgb(255, 140, 30) }, // Классика
    new[] { Color.FromArgb(200, 40, 40),   Color.FromArgb(255, 210, 60) }, // Железный (красно-золотой)
    new[] { Color.FromArgb(40, 45, 60),    Color.FromArgb(20, 20, 30) },   // Тёмный рыцарь
    new[] { Color.FromArgb(40, 90, 200),   Color.FromArgb(200, 30, 30) },  // Криптонианец (сине-красный)
    new[] { Color.FromArgb(40, 160, 70),   Color.FromArgb(20, 90, 40) },   // Зелёный лучник
    new[] { Color.FromArgb(200, 30, 40),   Color.FromArgb(40, 60, 160) },  // Алый паук
    new[] { Color.FromArgb(255, 200, 40),  Color.FromArgb(200, 140, 0) },  // Золотой бог
    new[] { Color.FromArgb(150, 220, 255), Color.FromArgb(60, 130, 200) }, // Ледяной титан
    new[] { Color.FromArgb(255, 100, 40),  Color.FromArgb(180, 30, 0) },   // Огненный демон
    new[] { Color.FromArgb(70, 70, 100),   Color.FromArgb(20, 20, 40) }    // Теневой ниндзя
};

        /// <summary>Количество скинов.</summary>
        public int SkinCount => SkinColors.Length;

        /// <summary>Имя скина по индексу.</summary>
        public string GetSkinName(int index)
        {
            if (index < 0 || index >= SkinNames.Length) return "Скин";
            return SkinNames[index];
        }

        /// <summary>Цена скина по индексу (0 — бесплатный).</summary>
        public static int GetSkinPrice(int index)
        {
            return index == 0 ? 0 : 20 + index * 15;
        }

        /// <summary>Генерирует птицу под скин и фазу крыла.</summary>
        public Bitmap GenerateBirdForSkin(int skinIndex, int wingPhase)
        {
            if (skinIndex < 0 || skinIndex >= SkinColors.Length) skinIndex = 0;
            var main = SkinColors[skinIndex][0];
            var accent = SkinColors[skinIndex][1];

            string key = $"bird_skin{skinIndex}_{wingPhase}.png";
            if (_cache.TryGetValue(key, out var cached)) return cached;

            var bmp = new Bitmap(96, 96);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (var shadow = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
                    g.FillEllipse(shadow, 14, 30, 68, 50);

                using (var body = new LinearGradientBrush(new Rectangle(10, 14, 72, 62), main, accent, 90f))
                    g.FillEllipse(body, 12, 18, 68, 56);

                using (var shine = new SolidBrush(Color.FromArgb(120, Color.White)))
                    g.FillEllipse(shine, 26, 24, 28, 16);

                g.FillEllipse(Brushes.White, 54, 28, 22, 22);
                g.FillEllipse(Brushes.Black, 62, 34, 10, 10);
                g.FillEllipse(Brushes.White, 65, 36, 4, 4);

                using (var beak = new LinearGradientBrush(new Rectangle(72, 44, 22, 18), main, accent, 90f))
                    g.FillPolygon(beak, new[] { new Point(72, 44), new Point(94, 52), new Point(72, 62) });

                int wingY = wingPhase == 0 ? 40 : wingPhase == 1 ? 26 : 52;
                using (var wing = new LinearGradientBrush(new Rectangle(10, wingY, 40, 26), main, accent, 45f))
                    g.FillEllipse(wing, 12, wingY, 42, 28);
                using (var wingEdge = new Pen(Color.FromArgb(180, accent), 2))
                    g.DrawEllipse(wingEdge, 12, wingY, 42, 28);

                // Если скин 1 (Железный) — добавим блик-маску
                if (skinIndex == 1)
                {
                    using (var mask = new SolidBrush(Color.FromArgb(120, Color.Gold)))
                        g.FillRectangle(mask, 20, 36, 50, 8);
                }
                // Тёмный рыцарь — плащ/уши
                if (skinIndex == 2)
                {
                    using (var cape = new SolidBrush(Color.FromArgb(180, Color.Black)))
                        g.FillPolygon(cape, new[] { new Point(10, 40), new Point(30, 14), new Point(40, 44) });
                }
                // Алый паук — паутинка
                if (skinIndex == 5)
                {
                    using (var web = new Pen(Color.FromArgb(180, Color.White), 1))
                    {
                        g.DrawLine(web, 20, 30, 40, 50);
                        g.DrawLine(web, 40, 30, 20, 50);
                    }
                }
                // Теневой ниндзя — повязка
                if (skinIndex == 9)
                {
                    using (var band = new SolidBrush(Color.FromArgb(200, Color.Red)))
                        g.FillRectangle(band, 50, 30, 30, 6);
                }
            }

            _cache[key] = bmp;
            return bmp;
        }

        private Bitmap GenerateGrass()
        {
            var bmp = new Bitmap(240, 60);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Мягкий кустик травы (не щётка!)
                using (var brush = new LinearGradientBrush(
                    new Rectangle(0, 10, 240, 50),
                    Color.FromArgb(90, 210, 90),
                    Color.FromArgb(25, 100, 35),
                    90f))
                {
                    for (int i = 0; i < 12; i++)
                    {
                        int cx = i * 20 + 10;
                        int w = 26;
                        int h = 22 + (i % 3) * 4;
                        g.FillEllipse(brush, cx - w / 2, 60 - h, w, h);
                    }
                }

                // Мелкие травинки сверху
                using (var blade = new Pen(Color.FromArgb(110, 230, 110), 2))
                {
                    for (int i = 0; i < 30; i++)
                    {
                        int x = i * 8 + 4;
                        g.DrawLine(blade, x, 40, x + (i % 2 == 0 ? 3 : -3), 28 - (i % 3) * 2);
                    }
                }
            }
            return bmp;
        }

        private Bitmap GenerateFog()
        {
            var bmp = new Bitmap(400, 160);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Мягкий овальный туман с полной прозрачностью по краям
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

        private Bitmap GenerateMountainFar()
        {
            var bmp = new Bitmap(500, 260);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Плавные далёкие горы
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

                // Лёгкая дымка сверху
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

        private Bitmap GeneratePipeCap()
        {
            return GeneratePipeCapCore(Color.FromArgb(110, 220, 70),
                                       Color.FromArgb(40, 150, 40),
                                       Color.FromArgb(10, 80, 10));
        }

        private Bitmap GeneratePipeCapEvening()
        {
            return GeneratePipeCapCore(Color.FromArgb(250, 190, 80),
                                       Color.FromArgb(190, 110, 30),
                                       Color.FromArgb(100, 40, 10));
        }

        private Bitmap GeneratePipeCapNight()
        {
            return GeneratePipeCapCore(Color.FromArgb(100, 120, 200),
                                       Color.FromArgb(40, 50, 120),
                                       Color.FromArgb(10, 15, 40));
        }

        private Bitmap GeneratePipeCapCore(Color c1, Color c2, Color c3)
        {
            var bmp = new Bitmap(104, 32); // высота 32, без прозрачных полос
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(c1); // фон заливаем, без прозрачности

                using (var brush = new LinearGradientBrush(new Rectangle(0, 0, 104, 32), c1, c2, 90f))
                    g.FillRectangle(brush, 0, 0, 104, 32);

                using (var hi = new SolidBrush(Color.FromArgb(120, Color.White)))
                    g.FillRectangle(hi, 14, 4, 12, 24);

                using (var pen = new Pen(Color.FromArgb(180, c3), 2))
                    g.DrawRectangle(pen, 1, 1, 102, 30);
            }
            return bmp;
        }

        // ---------- Облака ----------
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

        // ---------- Горы ----------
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

        // ---------- Кусты ----------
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

        // ---------- Солнце / Луна / Звезда ----------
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

        // бонусы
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
    }
}