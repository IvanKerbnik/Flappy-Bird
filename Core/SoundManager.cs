using System;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Text;

namespace Flappy_Bird.Core
{
    /// <summary>
    /// Менеджер звуков: фон через SoundPlayer (приглушённый WAV), эффекты через MCI (sfx).
    /// </summary>
    public class SoundManager
    {
        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(string cmd, StringBuilder buffer, int bufferSize, IntPtr hwnd);

        private readonly string _soundsDir;
        private SoundPlayer _bgm;
        private bool _bgmPlaying;

        /// <summary>Громкость 0-100 (0 — выкл).</summary>
        public int Volume { get; set; } = 80;

        /// <summary>Множитель громкости фона (0.35 — тише эффектов).</summary>
        private const float BgmQuietFactor = 0.35f;

        public SoundManager()
        {
            _soundsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds");
            string bgmPath = Path.Combine(_soundsDir, "bgm.wav");
            if (File.Exists(bgmPath))
            {
                try
                {
                    byte[] wav = File.ReadAllBytes(bgmPath);
                    byte[] quietWav = ScaleWavVolume(wav, BgmQuietFactor);
                    var ms = new MemoryStream(quietWav);
                    _bgm = new SoundPlayer(ms);
                    _bgm.Load();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Ошибка загрузки bgm: {ex.Message}");
                    _bgm = null;
                }
            }
            else
            {
                Debug.WriteLine($"bgm.wav не найден: {bgmPath}");
            }
        }

        /// <summary>Запуск фоновой музыки.</summary>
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
                Debug.WriteLine($"Ошибка запуска bgm: {ex.Message}");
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
                Debug.WriteLine($"Ошибка остановки bgm: {ex.Message}");
            }
        }

        /// <summary>Применяет новую громкость к фону.</summary>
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
                Mci("close sfx");
                int open = Mci($"open \"{path}\" type waveaudio alias sfx");
                if (open != 0)
                {
                    Debug.WriteLine($"MCI open sfx failed: {open}");
                    return;
                }

                Mci($"setaudio sfx volume to {Volume * 10}");
                Mci("play sfx from 0");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка эффекта {fileName}: {ex.Message}");
            }
        }

        /// <summary>
        /// Масштабирует амплитуду PCM WAV (16-bit) на заданный коэффициент.
        /// </summary>
        /// <param name="wav">Исходные байты WAV.</param>
        /// <param name="factor">Коэффициент (0..1).</param>
        /// <returns>Новый массив байтов WAV.</returns>
        private static byte[] ScaleWavVolume(byte[] wav, float factor)
        {
            if (factor >= 1f) return wav;

            byte[] result = (byte[])wav.Clone();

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

        private static int Mci(string cmd)
        {
            try
            {
                var sb = new StringBuilder(256);
                int res = mciSendString(cmd, sb, sb.Capacity, IntPtr.Zero);
                if (res != 0)
                    Debug.WriteLine($"MCI '{cmd}' -> {res}: {sb}");
                return res;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"MCI exception: {ex.Message}");
                return -1;
            }
        }
    }
}