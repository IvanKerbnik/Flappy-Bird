using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Flappy_Bird.Models
{
    /// <summary>
    /// Класс для сохранения прогресса и настроек игры в формате JSON.
    /// </summary>
    public class GameSaveData
    {
        /// <summary>Максимальный счет игрока.</summary>
        public int HighScore { get; set; } = 0;

        /// <summary>Текущий открытый уровень.</summary>
        public int UnblockLevel { get; set; } = 1;

        /// <summary>Громкость звука от 0 до 100.</summary>
        public int Volume { get; set; } = 80;

        /// <summary>Множитель силы гравитации (сложность).</summary>
        public float GravityMultiplier { get; set; } = 1.0f;

        /// <summary>Ширина зазора между трубами.</summary>
        public int PipeGap { get; set; } = 160;

        /// <summary>Скорость прокрутки.</summary>
        public float ScrollSpeed { get; set; } = 200f;

        /// <summary>Накопленные монеты для магазина.</summary>
        public int Coins { get; set; } = 0;

        /// <summary>Индекс выбранного скина.</summary>
        public int SelectedSkin { get; set; } = 0;

        /// <summary>Список купленных скинов (индексы).</summary>
        public List<int> UnlockedSkins { get; set; } = new List<int> { 0 };

        /// <summary>Список лимитированных скинов (индексы), выпавших из кейсов.</summary>
        public List<int> LimitedSkins { get; set; } = new List<int>();

        /// <summary>Счётчик открытых кейсов.</summary>
        public int CasesOpened { get; set; } = 0;

        /// <summary>Стоимость открытия кейса в монетах.</summary>
        public const int CasePrice = 50;

        /// <summary>Путь к файлу сохранения.</summary>
        public static readonly string SavePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "savegame.json");

        /// <summary>
        /// Загружает данные из JSON-файла или создает новые.
        /// </summary>
        /// <returns>Объект с сохраненными данными.</returns>
        public static GameSaveData Load()
        {
            try
            {
                if (!File.Exists(SavePath))
                    return new GameSaveData();

                string json = File.ReadAllText(SavePath);
                return JsonSerializer.Deserialize<GameSaveData>(json) ?? new GameSaveData();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки: {ex.Message}");
                return new GameSaveData();
            }
        }

        /// <summary>
        /// Сохраняет данные в JSON-файл.
        /// </summary>
        public void Save()
        {
            try
            {
                string json = JsonSerializer.Serialize(
                    this, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(SavePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения: {ex.Message}");
            }
        }

        /// <summary>Проверяет, куплен ли скин.</summary>
        /// <param name="index">Индекс скина.</param>
        /// <returns>true, если скин куплен.</returns>
        public bool IsSkinUnlocked(int index) => UnlockedSkins.Contains(index);

        /// <summary>Пытается купить скин, если хватает монет.</summary>
        /// <param name="index">Индекс скина.</param>
        /// <param name="price">Цена скина.</param>
        /// <returns>true, если покупка успешна.</returns>
        public bool TryBuySkin(int index, int price)
        {
            if (IsSkinUnlocked(index)) return true;
            if (Coins < price) return false;

            Coins -= price;
            UnlockedSkins.Add(index);
            Save();
            return true;
        }

        /// <summary>Проверяет, является ли скин лимитированным.</summary>
        /// <param name="index">Индекс скина.</param>
        /// <returns>true, если скин лимитированный.</returns>
        public bool IsLimitedSkin(int index) => LimitedSkins.Contains(index);

        /// <summary>
        /// Пытается открыть кейс за монеты.
        /// </summary>
        /// <param name="skinIndex">Индекс выпавшего скина.</param>
        /// <returns>true, если кейс открыт.</returns>
        public bool TryOpenCase(out int skinIndex)
        {
            skinIndex = -1;
            if (Coins < CasePrice) return false;

            Coins -= CasePrice;
            CasesOpened++;

            var rnd = new Random();
            int roll = rnd.Next(0, 100);

            if (roll < 60)       // 60% — обычные 1..9
                skinIndex = rnd.Next(1, 10);
            else if (roll < 80)  // 20% — лимитированные 10..14
                skinIndex = rnd.Next(10, 15);
            else if (roll < 94)  // 14% — редкие 15..17
                skinIndex = rnd.Next(15, 18);
            else                 // 6% — супер-редкие 18..19
                skinIndex = rnd.Next(18, 20);

            if (skinIndex >= 10 && !LimitedSkins.Contains(skinIndex))
                LimitedSkins.Add(skinIndex);

            if (!UnlockedSkins.Contains(skinIndex))
                UnlockedSkins.Add(skinIndex);

            Save();
            return true;
        }
    }
}