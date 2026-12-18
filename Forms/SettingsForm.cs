using Flappy_Bird.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flappy_Bird.Forms
{
    /// <summary>
    /// Форма настроек сложности и громкости
    /// </summary>
    public partial class SettingsForm : Form
    {
        private readonly GameSaveData _saveData;
        private NumericUpDown _numGravity;
        private NumericUpDown _numGap;
        private NumericUpDown _numSpeed;
        private NumericUpDown _numVolume;

        /// <summary>
        /// Конструктор формы настроек.
        /// </summary>
        /// <param name="saveData">Объект сохранения для редактирования.</param>
        public SettingsForm(GameSaveData saveData)
        {
            _saveData = saveData;

            Text = "Настройки сложности";
            ClientSize = new Size(420, 320);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(40, 44, 52);
            ForeColor = Color.White;

            Font = new Font("Segoe UI", 11);

            int y = 25;

            AddLabel("Гравитация (x0.5 - x2.0):", 20, y);
            _numGravity = AddNumeric(240, y, 0.5m, 2.0m, 0.1m, 1, (decimal)_saveData.GravityMultiplier);
            y += 45;

            AddLabel("Зазор между трубами:", 20, y);
            _numGap = AddNumeric(240, y, 120, 250, 10, 0, _saveData.PipeGap);
            y += 45;

            AddLabel("Скорость прокрутки:", 20, y);
            _numSpeed = AddNumeric(240, y, 120, 400, 10, 0, (decimal)_saveData.ScrollSpeed);
            y += 45;

            AddLabel("Громкость (0 - 100):", 20, y);
            _numVolume = AddNumeric(240, y, 0, 100, 5, 0, _saveData.Volume);
            y += 65;

            Button btnSave = MakeButton("Сохранить", 80, y, 120, 40, Color.FromArgb(76, 175, 80));
            btnSave.Click += OnSaveClick;

            Button btnCancel = MakeButton("Отмена", 220, y, 120, 40, Color.FromArgb(244, 67, 54));
            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Controls.AddRange(new Control[] { btnSave, btnCancel });
        }

        private void AddLabel(string text,int x,int y)
        {
            var lbl = new Label()
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11)
            };
            Controls.Add(lbl);
        }

        private NumericUpDown AddNumeric(int x,int y,decimal min,decimal max, decimal inc, int decimals, decimal value)
        {
            var num = new NumericUpDown
            {
                Location = new Point(x, y),
                Width = 140,
                Minimum = min,
                Maximum = max,
                Increment = inc,
                DecimalPlaces = decimals,
                Value = Math.Max(min, Math.Min(max, value)),
                BackColor = Color.FromArgb(60, 64, 72),
                ForeColor = Color.White,
                Font = new Font("Segor UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(num);
            return num;
        }

        private Button MakeButton (string text, int x, int y, int w, int h, Color backColor)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                Font = new Font("Segor UI", 11, FontStyle.Bold),
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor, 0.2f);
            btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor, 0.1f);
            return btn;
        }

        private void OnSaveClick(object sender, EventArgs e)
        {
            try
            {
                _saveData.GravityMultiplier = (float)_numGravity.Value;
                _saveData.PipeGap = (int)_numGap.Value;
                _saveData.ScrollSpeed = (float)_numSpeed.Value;
                _saveData.Volume = (int)_numVolume.Value; 
                _saveData.Save();

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения настроек: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
