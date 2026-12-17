using System;
using System.IO;
using System.Media;

namespace Flappy_Bird.Core
{
    /// <summary>
    /// Менеджер звуков: взмах, очки, удар. Фоновая музыка отключена.
    /// </summary>
    public class SoundManager
    {
        private readonly SoundPlayer _flap;
        private readonly SoundPlayer _score;
        private readonly SoundPlayer _hit;

        /// <summary>Громкость 0-100 (0 — выкл).</summary>
        public int Volume { get; set; } = 80;

        public SoundManager()
        {
            _flap = Load("flap.wav");
            _score = Load("score.wav");
            _hit = Load("hit.wav");
        }

        private SoundPlayer Load(string name)
        {
            string[] paths =
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds", name),
                Path.Combine("Sounds", name),
                name
            };

            foreach (var p in paths)
            {
                if (File.Exists(p))
                {
                    try
                    {
                        var sp = new SoundPlayer(p);
                        sp.Load();
                        return sp;
                    }
                    catch { }
                }
            }
            return null;
        }

        /// <summary>Запуск фоновой музыки (не используется).</summary>
        public void StartBgm() { }

        /// <summary>Остановка фоновой музыки (не используется).</summary>
        public void StopBgm() { }

        /// <summary>Звук взмаха.</summary>
        public void PlayFlap() => Play(_flap);

        /// <summary>Звук очка.</summary>
        public void PlayScore() => Play(_score);

        /// <summary>Звук удара.</summary>
        public void PlayHit() => Play(_hit);

        private void Play(SoundPlayer player)
        {
            if (player == null || Volume <= 0) return;
            try
            {
                player.Stop();
                player.Play();
            }
            catch { }
        }
    }
}