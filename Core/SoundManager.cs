using System.IO;
using System.Media;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flappy_Bird.Core
{
    /// <summary>
    /// Менеджер звуков.
    /// </summary>
    internal class SoundManager
    {
        private SoundPlayer _flapSound;
        private SoundPlayer _scoreSound;
        private SoundPlayer _hitSound;

        /// <summary>Громкость 0-100.</summary>
        public int Volume { get; set; } = 80;

        /// <summary>
        /// Загружает звуки из папку Sounds.
        /// </summary>
        public SoundManager()
        {
            LoadSound("flap.wav", out _flapSound);
            LoadSound("score.wav", out _scoreSound);
            LoadSound("hit.wav", out _hitSound);
        }

        public void LoadSound(string faleName, out SoundPlayer player)
        {
            string path = Path.Combine("Sounds", faleName);
            player = File.Exists(path) ? new SoundPlayer(path) : null;
        }

        /// <summary>Звук прыжка.</summary>
        public void PlayFlap() => Play(_flapSound);

        /// <summary>Звук сбора монеты/очка.</summary>
        public void PlayScore() => Play(_scoreSound);

        /// <summary>Звук удара.</summary>
        public void PlayHit() => Play(_hitSound);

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
