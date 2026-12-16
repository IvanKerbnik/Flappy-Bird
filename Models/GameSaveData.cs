using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Flappy_Bird.Models
{
    /// <summary>
    /// Класс для сохранения прогресса и настроек игры в формате JSON
    /// </summary>
    public class GameSaveData
    {
        /// <summary>Максимальный счет игрока.</summary>
        public int HighScore { get; set; } = 0;

        /// <summary>Текущий открытый уровень.</summary>
        public int UnblockLevel { get; set; } = 1;

        /// <summary>Громкость звука от 0 до 100.</summary>
        public int Volume { get; set; } = 80;

        /// <summary>Множитель силы гравитаци (сложность).</summary>
        public float GravityMultiplier { get; set; } = 1.0f;

        /// <summary>Ширина зазора между трубами.</summary>
        public int PipeGap { get; set; } = 160;

        /// <summary>Скорость прокрутки.</summary>
        public float ScrollSpeed { get; set; } = 200f;

        public static readonly string SavePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "savegame.json");

        /// <summary>
        /// Загружает данные с JSON-файла или создает новые.
        /// </summary>
        /// <returns>  Объект с соханенными данными.</returns>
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
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки: { ex.Message}");
                return new GameSaveData();
            }
        }

        /// <summary>
        /// Сохраняем данные в JSON-файл.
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
    }
}
