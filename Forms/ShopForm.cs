using System;
using System.Drawing;
using System.Windows.Forms;
using Flappy_Bird.Core;
using Flappy_Bird.Models;

namespace Flappy_Bird.Forms
{
    /// <summary>
    /// Магазин скинов за накопленные монеты.
    /// </summary>
    public partial class ShopForm : Form
    {
        private readonly GameSaveData _save;
        private readonly AssetManager _assets;
        private readonly Label _lblCoins;
        private readonly Panel _panel;

        /// <summary>
        /// Конструктор магазина.
        /// </summary>
        /// <param name="save">Объект сохранения.</param>
        /// <param name="assets">Менеджер текстур.</param>
        public ShopForm(GameSaveData save, AssetManager assets)
        {
            _save = save;
            _assets = assets;

            Text = "Магазин скинов";
            ClientSize = new Size(760, 560);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(30, 34, 44);
            ForeColor = Color.White;

            _lblCoins = new Label
            {
                Text = $"Монеты: {_save.Coins}",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Gold,
                Location = new Point(20, 15),
                AutoSize = true
            };
            Controls.Add(_lblCoins);

            _panel = new Panel
            {
                Location = new Point(20, 60),
                Size = new Size(720, 480),
                AutoScroll = true,
                BackColor = Color.FromArgb(40, 45, 58)
            };
            Controls.Add(_panel);

            BuildGrid();
        }

        /// <summary>
        /// Строит сетку карточек скинов.
        /// </summary>
        private void BuildGrid()
        {
            _panel.Controls.Clear();

            int cols = 5;
            int cellW = 130;
            int cellH = 190;

            for (int i = 0; i < _assets.SkinCount; i++)
            {
                int idx = i;
                int col = i % cols;
                int row = i / cols;

                var cell = new Panel
                {
                    Location = new Point(10 + col * cellW, 10 + row * cellH),
                    Size = new Size(cellW - 10, cellH - 10),
                    BackColor = Color.FromArgb(55, 60, 75)
                };

                var pic = new PictureBox
                {
                    Image = _assets.GenerateBirdForSkin(idx, 0),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Location = new Point(10, 10),
                    Size = new Size(cellW - 30, 80)
                };
                cell.Controls.Add(pic);

                var lblName = new Label
                {
                    Text = _assets.GetSkinName(idx),
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(6, 95),
                    Size = new Size(cellW - 20, 18),
                    AutoEllipsis = true
                };
                cell.Controls.Add(lblName);

                int price = AssetManager.GetSkinPrice(idx);
                bool unlocked = _save.IsSkinUnlocked(idx);

                var btn = new Button
                {
                    Text = unlocked
                        ? (_save.SelectedSkin == idx ? "Выбран" : "Выбрать")
                        : $"{price} монет",
                    Location = new Point(10, 125),
                    Size = new Size(cellW - 30, 36),
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    BackColor = unlocked
                        ? (_save.SelectedSkin == idx ? Color.SeaGreen : Color.SteelBlue)
                        : Color.FromArgb(180, 140, 40),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => OnSkinClick(idx, price, unlocked);

                cell.Controls.Add(btn);
                _panel.Controls.Add(cell);
            }
        }

        /// <summary>
        /// Обработка нажатия на кнопку скина.
        /// </summary>
        private void OnSkinClick(int idx, int price, bool unlocked)
        {
            if (unlocked)
            {
                _save.SelectedSkin = idx;
                _save.Save();
            }
            else
            {
                if (_save.TryBuySkin(idx, price))
                {
                    _save.SelectedSkin = idx;
                    _save.Save();
                }
                else
                {
                    MessageBox.Show("Недостаточно монет!", "Магазин",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            _lblCoins.Text = $"Монеты: {_save.Coins}";
            BuildGrid();
        }
    }
}