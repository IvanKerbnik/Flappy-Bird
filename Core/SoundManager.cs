using System;
using System.IO;
using System.Media;

namespace Flappy_Bird.Core
{
    /// <summary>
    /// Менеджер звуков: взмах, очки, удар с реальной регулировкой громкости.
    /// </summary>
    public class SoundManager
    {
        private readonly string _soundsDir;

        /// <summary>Громкость 0-100 (0 — выкл).</summary>
        public int Volume { get; set; } = 80;

        public SoundManager()
        {
            _soundsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds");
        }

        /// <summary>Запуск фоновой музыки (не используется).</summary>
        public void StartBgm() { }

        /// <summary>Остановка фоновой музыки (не используется).</summary>
        public void StopBgm() { }

        /// <summary>Звук взмаха.</summary>
        public void PlayFlap() => Play("flap.wav");

        /// <summary>Звук очка.</summary>
        public void PlayScore() => Play("score.wav");

        /// <summary>Звук удара.</summary>
        public void PlayHit() => Play("hit.wav");

        private void Play(string fileName)
        {
            if (Volume <= 0) return;

            string path = Path.Combine(_soundsDir, fileName);
            if (!File.Exists(path)) return;

            try
            {
                byte[] data = File.ReadAllBytes(path);
                byte[] scaled = ScaleWavVolume(data, Volume);
                var ms = new MemoryStream(scaled);
                var sp = new SoundPlayer(ms);
                sp.Play();
            }
            catch { }
        }

        /// <summary>
        /// Масштабирует громкость PCM WAV (16-bit) в диапазоне 0-100.
        /// </summary>
        private byte[] ScaleWavVolume(byte[] wav, int volume)
        {
            if (volume >= 100) return wav;
            if (volume <= 0) return wav;

            byte[] result = (byte[])wav.Clone();
            float factor = volume / 100f;

            // Ищем начало данных "data"
            int dataIndex = -1;
            for (int i = 0; i < result.Length - 4; i++)
            {
                if (result[i] == 'd' && result[i + 1] == 'a' && result[i + 2] == 't' && result[i + 3] == 'a')
                {
                    dataIndex = i + 8;
                    break;
                }
            }

            if (dataIndex < 0 || dataIndex + 4 >= result.Length) return result;

            // Данные PCM 16-bit — по 2 байта на сэмпл
            for (int i = dataIndex; i + 1 < result.Length; i += 2)
            {
                short sample = BitConverter.ToInt16(result, i);
                sample = (short)(sample * factor);
                byte[] bytes = BitConverter.GetBytes(sample);
                result[i] = bytes[0];
                result[i + 1] = bytes[1];
            }

            return result;
        }
    }
}