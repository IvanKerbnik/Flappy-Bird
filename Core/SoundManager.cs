using System;
using System.Diagnostics;
using System.IO;
using System.Media;

namespace Flappy_Bird.Core
{
    /// <summary>
    /// Менеджер звуков: фон через PlayLooping, эффекты через временные SoundPlayer.
    /// </summary>
    public class SoundManager
    {
        private readonly string _soundsDir;
        private SoundPlayer _bgm;
        private bool _bgmPlaying;

        /// <summary>Громкость 0-100 (0 — выкл).</summary>
        public int Volume { get; set; } = 80;

        public SoundManager()
        {
            _soundsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds");
            string bgmPath = Path.Combine(_soundsDir, "bgm.wav");
            if (File.Exists(bgmPath))
            {
                try
                {
                    _bgm = new SoundPlayer(bgmPath);
                    _bgm.Load();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Ошибка загрузки bgm: {ex.Message}");
                    _bgm = null;
                }
            }
        }

        /// <summary>Запуск фоновой музыки (цикл).</summary>
        public void StartBgm()
        {
            if (_bgm == null || Volume <= 0 || _bgmPlaying) return;
            try
            {
                _bgm.PlayLooping();
                _bgmPlaying = true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка запуска фона: {ex.Message}");
            }
        }

        /// <summary>Остановка фоновой музыки.</summary>
        public void StopBgm()
        {
            if (!_bgmPlaying) return;
            try
            {
                _bgm?.Stop();
                _bgmPlaying = false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка остановки фона: {ex.Message}");
            }
        }

        /// <summary>Применяет новую громкость (перезапуск фона).</summary>
        public void ApplyBgmVolume()
        {
            if (_bgmPlaying && Volume > 0)
            {
                StopBgm();
                StartBgm();
            }
        }

        /// <summary>Звук взмаха крыльев.</summary>
        public void PlayFlap() => PlayEffect("flap.wav");

        /// <summary>Звук прохождения трубы / сбора монеты.</summary>
        public void PlayScore() => PlayEffect("score.wav");

        /// <summary>Звук удара при проигрыше.</summary>
        public void PlayHit() => PlayEffect("hit.wav");

        private void PlayEffect(string fileName)
        {
            if (Volume <= 0) return;
            string path = Path.Combine(_soundsDir, fileName);
            if (!File.Exists(path)) return;

            try
            {
                // Каждый эффект — новый экземпляр SoundPlayer, чтобы не трогать фон
                var sp = new SoundPlayer(path);
                sp.Play();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка эффекта {fileName}: {ex.Message}");
            }
        }
    }
}