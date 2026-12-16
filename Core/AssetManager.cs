using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace Flappy_Bird.Core
{
    /// <summary>
    /// Менеджер текстур: генерирует и кэширует красивый спрайты в папку Assets.
    /// </summary>
    public class AssetManager
    {
        private readonly string _assetsDir;
        private readonly Dictionary<string, Bitmap> _cache = new Dictionary<string, Bitmap>();

        /// <summary>Путь к папке ассетов.</summary>
        public string AssetsDir => _assetsDir;

        /// <summary>Конструктор: созает папку и генерирует текстуры.</summary>
        public AssetManager()
        {
            _assetsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets");
            if (!Directory.Exists(_assetsDir))
                Directory.CreateDirectory(_assetsDir);

            GenerateAll();
        }

        public void GenerateAll()
        {
            for (int i = 0; i < 3; i++)
                SaveIfNotExits($"bird_{i}.png", GenerateBird(i));

            SaveIfNotExits("pipe_body.png", GeneratePipeBody());
            SaveIfNotExits("pipe_cap.png", GeneratePipeCap());
            SaveIfNotExits("cloud.png", GenerateCloud());
            SaveIfNotExits("mountain.png", GenerateMountain());
            SaveIfNotExits("bush.png", GenerateBush());
            SaveIfNotExits("sun.png", GenerateSun());
            SaveIfNotExits("star.png", GenerateStar());
            SaveIfNotExits("coin.png", GenerateCoin());
            SaveIfNotExits("moon.png", GenerateMoon());
            SaveIfNotExits("shield.png", GenerateShield());
            SaveIfNotExits("small.png", GenerateSmall());
        }

        private void SaveIfNotExits (string name, Bitmap bmp)
        {
            string path = Path.Combine(_assetsDir, name);
            if (!File.Exists(path))
            {
                try { bmp.Save(path,ImageFormat.Png); } catch { }
            }
            _cache[name] = bmp;
        }

        /// <summary>Получить текстуру по имени</summary>
        public Bitmap Get (string name)
        {
            if (_cache.TryGetValue(name,out var bmp)) return bmp;
            string path = Path.Combine(_assetsDir, name);
            if (File.Exists(path))
            {
                var loaded = new Bitmap(path);
                _cache[name] = loaded;
                return loaded;
            }
            return null;
        }

        private Bitmap GenerateBird(int wingPhase)
        {
            var bmp = new Bitmap(64, 64);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // тело
                using (var bodyBrush = new LinearGradientBrush(
                    new Rectangle(8, 10, 48, 44), Color.Gold, Color.Orange, 90f))
                {
                    g.FillEllipse(bodyBrush, 8, 12, 44, 38);
                }

                // глаз
                g.FillEllipse(Brushes.White, 36, 18, 14, 14);
                g.FillEllipse(Brushes.Black, 41, 22, 7, 7);

                // клюв
                using (var beakBrush = new SolidBrush(Color.FromArgb(255, 140, 0)))
                {
                    g.FillPolygon(beakBrush, new[]
                    {
                        new Point(48,30),
                        new Point(62,36),
                        new Point(48,42)
                    });
                }

                // крыло
                int wingY = wingPhase == 0 ? 26 : wingPhase == 1 ? 18 : 34;
                using (var wingBrush = new LinearGradientBrush(
                    new Rectangle(6, wingY, 26, 18), Color.Orange, Color.DarkOrange, 45f))
                {
                    g.FillEllipse(wingBrush, 8, wingY, 28, 18);
                }
            }
            return bmp;
        }

        private Bitmap GeneratePipeBody()
        {
            var bmp = new Bitmap(80, 100);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (var brush = new LinearGradientBrush(
                    new Rectangle(0, 0, 80, 100), Color.LimeGreen, Color.ForestGreen, 0f))
                {
                    g.FillRectangle(brush, 6, 0, 68, 100);
                }
                // блик
                using (var highlight = new SolidBrush(Color.FromArgb(90, Color.White)))
                    g.FillRectangle(highlight, 14, 0, 8, 100);
                // тень
                using (var shadow = new SolidBrush(Color.FromArgb(70, Color.Black)))
                    g.FillRectangle(shadow, 60, 0, 14, 100);
        
            }
            return bmp;
        }

        private Bitmap GeneratePipeCap()
        {
            var bmp = new Bitmap(90, 30);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (var brush = new LinearGradientBrush(
                    new Rectangle(0, 0, 90, 30), Color.LimeGreen, Color.DarkGreen, 90f))
                {
                    g.FillRectangle(brush, 0, 0, 90, 26);
                }
                using (var pen = new Pen(Color.ForestGreen,2))
                    g.DrawRectangle(pen, 0, 0, 89, 25);
                using (var highlight = new SolidBrush(Color.FromArgb(110, Color.White)))
                    g.FillRectangle(highlight, 12, 4, 10, 18);

            }
            return bmp;
        }

        private Bitmap GenerateCloud()
        {
            var bmp = new Bitmap(200, 100);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode= SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var brush = new SolidBrush(Color.FromArgb(230,Color.White)))
                {
                    g.FillEllipse(brush, 20, 40, 60, 45);
                    g.FillEllipse(brush, 60, 20, 80, 60);
                    g.FillEllipse(brush, 110, 40, 65, 45);
                    g.FillEllipse(brush, 70, 45, 60, 40);
                }

            }
            return bmp;
        }

        private Bitmap GenerateMountain()
        {
            var bmp = new Bitmap(300, 200);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (var brush = new LinearGradientBrush(
                    new Rectangle(0,0,300,200),Color.SlateBlue,Color.DarkSlateBlue,90f))
                {
                    g.FillPolygon(brush, new[]
                    {
                        new Point(0,200),
                        new Point(150,20),
                        new Point(300,200)
                    });
                    
                }
                // снег 
                using (var snow = new SolidBrush(Color.White))
                {
                    g.FillPolygon(snow, new[]
                    {
                        new Point(150,20),
                        new Point(175,70),
                        new Point(155,65),
                        new Point(140,80),
                        new Point(125,70),

                    });
                }

            }
            return bmp;
        }

        private Bitmap GenerateBush()
        {
            var bmp = new Bitmap(180, 120);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var brush = new LinearGradientBrush(
                    new Rectangle(0,0,180,120),Color.SeaGreen,Color.DarkGreen,90f))
                {
                    g.FillEllipse(brush, 10, 40, 70, 70);
                    g.FillEllipse(brush, 60, 20, 80, 90);
                    g.FillEllipse(brush, 110, 50, 60, 60);
                }

            }
            return bmp;
        }

        private Bitmap GenerateSun()
        {
            var bmp = new Bitmap(120, 120);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var glow = new SolidBrush(Color.FromArgb(80, Color.Yellow)))
                    g.FillEllipse(glow, 0, 0, 120, 120);
                using (var sun = new SolidBrush(Color.Gold))
                    g.FillEllipse(sun, 25, 25, 70, 70);             
            }
            return bmp;
        }

        private Bitmap GenerateMoon()
        {
            var bmp = new Bitmap(120, 120);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var glow = new SolidBrush(Color.FromArgb(60, Color.LightYellow)))
                    g.FillEllipse(glow, 0, 0, 120, 120);
                using (var moon = new SolidBrush(Color.FromArgb(240, 240, 220)))
                    g.FillEllipse(moon, 25, 25, 70, 70);
                // кратеры
                using (var crater = new SolidBrush(Color.FromArgb(200,200,180)))
                {
                    g.FillEllipse(crater, 45, 45, 14, 14);
                    g.FillEllipse(crater, 65, 60, 10, 10);
                    g.FillEllipse(crater, 55, 75, 8, 8);
                }

            }
            return bmp;
        }

        private Bitmap GenerateStar()
        {
            var bmp = new Bitmap(20, 20);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var brush = new SolidBrush(Color.White))
                {
                    g.FillPolygon(brush, new[]
                    {
                        new Point(10,0),new Point(12,8),
                        new Point(20,10),new Point(12,12),
                        new Point(10,20),new Point(8,12),
                        new Point(0,10),new Point(8,8),
                    });
                    
                }

            }
            return bmp;
        }

        private Bitmap GenerateCoin()
        {
            var bmp = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var brush = new LinearGradientBrush(
                    new Rectangle(0, 0, 32, 32), Color.Yellow, Color.DarkGoldenrod, 45f))
                {
                    g.FillEllipse(brush, 2, 2, 28, 28);
                }
                    
                using (var pen = new Pen(Color.DarkGoldenrod,2))
                    g.DrawEllipse(pen, 2, 2, 28, 28);
                using (var inner = new SolidBrush(Color.FromArgb(150, Color.White)))
                    g.FillEllipse(inner, 8, 6, 8, 12);
            }
            return bmp;
        }

        private Bitmap GenerateShield()
        {
            var bmp = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var brush = new SolidBrush(Color.Cyan))
                    g.FillEllipse(brush,2,2, 28, 28);
                using (var pen = new Pen(Color.DeepSkyBlue,3))
                    g.DrawEllipse(pen, 4, 4, 24, 24);
                using (var shine = new SolidBrush(Color.FromArgb(180, Color.White)))
                    g.FillEllipse(shine, 8, 6, 8, 10);
            }
            return bmp;
        }

        private Bitmap GenerateSmall()
        {
            var bmp = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var brush = new SolidBrush(Color.Cyan))
                    g.FillEllipse(brush, 2, 2, 28, 28);
                using (var pen = new Pen(Color.White, 2))
                {
                    g.DrawLine(pen, 16, 8, 16, 24);
                    g.DrawLine(pen, 8, 16, 24, 16);
                }
            }
            return bmp;
        }
    }
}
