using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Flappy_Bird.Models;

namespace Flappy_Bird.Forms
{
    /// <summary>
    /// Игровая форма настроек сложности и громкости (кастомный рендер).
    /// </summary>
    public partial class SettingsForm : Form
    {
        private readonly GameSaveData _saveData;

        // Слайдеры-«ползунки» (кастомные)
        private float _gravity;
        private int _gap;
        private int _speed;
        private int _volume;

        // Области слайдеров для мыши
        private readonly Rectangle _rectGravity = new Rectangle(220, 100, 340, 24);
        private readonly Rectangle _rectGap = new Rectangle(220, 170, 340, 24);
        private readonly Rectangle _rectSpeed = new Rectangle(220, 240, 340, 24);
        private readonly Rectangle _rectVolume = new Rectangle(220, 310, 340, 24);

        // Кнопки
        private readonly Rectangle _btnSave = new Rectangle(120, 380, 180, 48);
        private readonly Rectangle _btnCancel = new Rectangle(320, 380, 180, 48);

        private int _dragSlider = -1; // 0..3

        /// <summary>Конструктор формы настроек.</summary>
        /// <param name="saveData">Объект сохранения для редактирования.</param>
        public SettingsForm(GameSaveData saveData)
        {
            _saveData = saveData;

            _gravity = _saveData.GravityMultiplier;
            _gap = _saveData.PipeGap;
            _speed = (int)_saveData.ScrollSpeed;
            _volume = _saveData.Volume;

            Text = "Настройки";
            ClientSize = new Size(680, 460);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(25, 30, 45);

            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);

            MouseDown += OnMouseDown;
            MouseMove += OnMouseMove;
            MouseUp += OnMouseUp;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Градиентный фон
            using (var bg = new LinearGradientBrush(
                new Rectangle(0, 0, ClientSize.Width, ClientSize.Height),
                Color.FromArgb(30, 40, 70),
                Color.FromArgb(10, 15, 30),
                90f))
            {
                g.FillRectangle(bg, 0, 0, ClientSize.Width, ClientSize.Height);
            }

            // Заголовок с тенью
            using (var font = new Font("Segoe UI", 26, FontStyle.Bold))
            {
                string title = "НАСТРОЙКИ";
                var size = g.MeasureString(title, font);
                float x = (ClientSize.Width - size.Width) / 2f;
                using (var shadow = new SolidBrush(Color.FromArgb(140, Color.Black)))
                    g.DrawString(title, font, shadow, x + 3, 23);
                using (var brush = new SolidBrush(Color.FromArgb(255, 230, 120)))
                    g.DrawString(title, font, brush, x, 20);
            }

            // Подписи и слайдеры
            DrawSliderRow(g, "Гравитация", $"{_gravity:0.0}x", _rectGravity,
                Normalize(_gravity, 0.5f, 2.0f), Color.FromArgb(80, 180, 255));

            DrawSliderRow(g, "Зазор", $"{_gap} px", _rectGap,
                (_gap - 100f) / (250f - 100f), Color.FromArgb(100, 220, 120));

            DrawSliderRow(g, "Скорость", $"{_speed}", _rectSpeed,
                (_speed - 120f) / (400f - 120f), Color.FromArgb(255, 190, 80));

            DrawSliderRow(g, "Громкость", $"{_volume}%", _rectVolume,
                _volume / 100f, Color.FromArgb(255, 100, 140));

            // Кнопки
            DrawButton(g, _btnSave, "СОХРАНИТЬ", Color.FromArgb(60, 180, 75));
            DrawButton(g, _btnCancel, "ОТМЕНА", Color.FromArgb(200, 60, 60));

            // Подсказка
            using (var font = new Font("Segoe UI", 9, FontStyle.Italic))
            using (var brush = new SolidBrush(Color.FromArgb(150, Color.White)))
            {
                g.DrawString("Перетаскивайте ползунки мышью. Esc — отмена.",
                    font, brush, 20, ClientSize.Height - 25);
            }
        }

        private void DrawSliderRow(Graphics g, string label, string valueText,
            Rectangle rect, float t, Color accent)
        {
            t = Math.Max(0f, Math.Min(1f, t));

            // Подпись
            using (var font = new Font("Segoe UI", 12, FontStyle.Bold))
            using (var shadow = new SolidBrush(Color.FromArgb(140, Color.Black)))
            using (var brush = new SolidBrush(Color.White))
            {
                g.DrawString(label, font, shadow, 31, rect.Y + 13);
                g.DrawString(label, font, brush, 30, rect.Y + 12);
            }

            // Значение справа
            using (var font = new Font("Segoe UI", 12, FontStyle.Bold))
            using (var brush = new SolidBrush(accent))
            {
                var size = g.MeasureString(valueText, font);
                float vx = ClientSize.Width - size.Width - 20; // 20px от правого края
                g.DrawString(valueText, font, brush, vx, rect.Y + 12);
            }

            // Фон-дорожка
            using (var track = new SolidBrush(Color.FromArgb(70, 80, 100)))
                g.FillRectangle(track, rect.X, rect.Y + 6, rect.Width, 12);

            // Заполнение
            int fillW = (int)(rect.Width * t);
            using (var fill = new LinearGradientBrush(
                new Rectangle(rect.X, rect.Y + 6, Math.Max(1, fillW), 12),
                accent, ControlPaint.Dark(accent, 0.2f), 0f))
            {
                g.FillRectangle(fill, rect.X, rect.Y + 6, fillW, 12);
            }

            // Ползунок
            int thumbX = rect.X + fillW;
            using (var thumb = new SolidBrush(Color.White))
                g.FillEllipse(thumb, thumbX - 10, rect.Y + 2, 20, 20);
            using (var thumbBorder = new Pen(accent, 3))
                g.DrawEllipse(thumbBorder, thumbX - 10, rect.Y + 2, 20, 20);
        }

        private void DrawButton(Graphics g, Rectangle rect, string text, Color baseColor)
        {
            bool hover = rect.Contains(PointToClient(Cursor.Position));

            using (var brush = new LinearGradientBrush(rect,
                hover ? ControlPaint.Light(baseColor, 0.2f) : baseColor,
                hover ? baseColor : ControlPaint.Dark(baseColor, 0.15f),
                90f))
            {
                g.FillRectangle(brush, rect);
            }

            using (var border = new Pen(Color.FromArgb(180, Color.White), 2))
                g.DrawRectangle(border, rect);

            using (var font = new Font("Segoe UI", 12, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.White))
            {
                var size = g.MeasureString(text, font);
                float x = rect.X + (rect.Width - size.Width) / 2f;
                float y = rect.Y + (rect.Height - size.Height) / 2f;
                g.DrawString(text, font, brush, x, y);
            }
        }

        private static float Normalize(float value, float min, float max)
        {
            return (value - min) / (max - min);
        }

        private static float Clamp01(float t) => Math.Max(0f, Math.Min(1f, t));

        private void OnMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            if (_rectGravity.Contains(e.Location)) _dragSlider = 0;
            else if (_rectGap.Contains(e.Location)) _dragSlider = 1;
            else if (_rectSpeed.Contains(e.Location)) _dragSlider = 2;
            else if (_rectVolume.Contains(e.Location)) _dragSlider = 3;
            else if (_btnSave.Contains(e.Location)) SaveAndClose();
            else if (_btnCancel.Contains(e.Location)) { DialogResult = DialogResult.Cancel; Close(); }

            if (_dragSlider >= 0) UpdateSlider(e.X);
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (_dragSlider >= 0) UpdateSlider(e.X);
            Invalidate();
        }

        private void OnMouseUp(object sender, MouseEventArgs e)
        {
            _dragSlider = -1;
        }

        private void UpdateSlider(int mouseX)
        {
            switch (_dragSlider)
            {
                case 0:
                    {
                        float t = Clamp01((mouseX - _rectGravity.X) / (float)_rectGravity.Width);
                        _gravity = 0.5f + t * (2.0f - 0.5f);
                        break;
                    }
                case 1:
                    {
                        float t = Clamp01((mouseX - _rectGap.X) / (float)_rectGap.Width);
                        _gap = (int)(100 + t * (250 - 100));
                        break;
                    }
                case 2:
                    {
                        float t = Clamp01((mouseX - _rectSpeed.X) / (float)_rectSpeed.Width);
                        _speed = (int)(120 + t * (400 - 120));
                        break;
                    }
                case 3:
                    {
                        float t = Clamp01((mouseX - _rectVolume.X) / (float)_rectVolume.Width);
                        _volume = (int)(t * 100);
                        break;
                    }
            }
            Invalidate();
        }

        private void SaveAndClose()
        {
            try
            {
                _saveData.GravityMultiplier = _gravity;
                _saveData.PipeGap = _gap;
                _saveData.ScrollSpeed = _speed;
                _saveData.Volume = _volume;
                _saveData.Save();

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}