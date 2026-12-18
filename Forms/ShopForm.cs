using System;
using System.Drawing;
using System.Windows.Forms;
using Flappy_Bird.Core;
using Flappy_Bird.Models;

namespace Flappy_Bird.Forms
{
    /// <summary>
    /// Магазин скинов и кейсов.
    /// </summary>
    public partial class ShopForm : Form
    {
        private readonly GameSaveData _save;
        private readonly AssetManager _assets;
        private readonly Label _lblCoins;
        private readonly Panel _panel;
        private Button _btnCase;

        /// <summary>Конструктор магазина.</summary>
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

            _btnCase = new Button
            {
                Text = $"🎁 Открыть кейс ({GameSaveData.CasePrice} монет)",
                Location = new Point(420, 12),
                Size = new Size(300, 36),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(180, 90, 220),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _btnCase.FlatAppearance.BorderSize = 0;
            _btnCase.Click += (s, e) => OpenCase();
            Controls.Add(_btnCase);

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

                bool limited = idx >= 10;
                bool unlocked = _save.IsSkinUnlocked(idx);

                var cell = new Panel
                {
                    Location = new Point(10 + col * cellW, 10 + row * cellH),
                    Size = new Size(cellW - 10, cellH - 10),
                    BackColor = limited ? Color.FromArgb(70, 60, 90) : Color.FromArgb(55, 60, 75)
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
                    Text = (limited ? "✨ " : "") + _assets.GetSkinName(idx),
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    ForeColor = limited ? Color.Gold : Color.White,
                    Location = new Point(6, 95),
                    Size = new Size(cellW - 20, 18),
                    AutoEllipsis = true
                };
                cell.Controls.Add(lblName);

                int price = AssetManager.GetSkinPrice(idx);

                var btn = new Button
                {
                    Text = unlocked
                        ? (_save.SelectedSkin == idx ? "Выбран" : "Выбрать")
                        : (limited ? "Только из кейса" : $"{price} монет"),
                    Location = new Point(10, 125),
                    Size = new Size(cellW - 30, 36),
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    BackColor = unlocked
                        ? (_save.SelectedSkin == idx ? Color.SeaGreen : Color.SteelBlue)
                        : (limited ? Color.FromArgb(120, 80, 160) : Color.FromArgb(180, 140, 40)),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = unlocked || !limited ? Cursors.Hand : Cursors.Default,
                    Enabled = unlocked || !limited
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => OnSkinClick(idx, price, unlocked, limited);

                cell.Controls.Add(btn);
                _panel.Controls.Add(cell);
            }
        }

        private void OnSkinClick(int idx, int price, bool unlocked, bool limited)
        {
            if (limited && !unlocked) return;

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

        private void OpenCase()
        {
            if (!_save.TryOpenCase(out int skin))
            {
                MessageBox.Show("Недостаточно монет для кейса!", "Кейс",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _lblCoins.Text = $"Монеты: {_save.Coins}";
            BuildGrid();

            using (var cf = new CaseForm(_save, _assets, skin))
            {
                cf.ShowDialog();
            }
        }
    }
}