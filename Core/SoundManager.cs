using System.IO;
using System.Media;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flappy_Bird.Core
{
    /// <summary>
    /// Менеджер звуков: фон, взмах, очки, удар.
    /// </summary>
    internal class SoundManager
    {
        private SoundPlayer _flap;
        private SoundPlayer _score;
        private SoundPlayer _hit;
        private SoundPlayer _bgm;

        /// <summary>Громкость 0-100.</summary>
        public int Volume { get; set; } = 80;

        /// <summary>
        /// Загружает звуки из папку Sounds.
        /// </summary>
        public SoundManager()
        {
            Load("flap.wav", out _flap);
            Load("score.wav", out _score);
            Load("hit.wav", out _hit);
            Load("bgm.wav", out _bgm);
        }

        public void Load(string Name, out SoundPlayer player)
        {
            string path = Path.Combine("Sounds", Name);
            player = File.Exists(path) ? new SoundPlayer(path) : null;
        }
        /// <summary>Запуск фоновой музыки.</summary>
        public void StartBgm()
        {
            if (_bgm == null || Volume <= 0) return;
            try { _bgm.PlayLooping(); } catch {}
        }

        /// <summary>Остановка фоновой музыки.</summary>
        public void StopBgm()
        {
            try { _bgm?.Stop(); } catch { }
        }

        /// <summary>Звук взмаха.</summary>
        public void PlayFlap() => Play(_flap);


        /// <summary>Звук сбора монеты/очка.</summary>
        public void PlayScore() => Play(_score);

        /// <summary>Звук удара.</summary>
        public void PlayHit() => Play(_hit);

        private void Play(SoundPlayer player)
        {
            if (player == null || Volume <= 0)
                return;
            try
            {
                player.Play();
            }
            catch { }
        }
    }
}
