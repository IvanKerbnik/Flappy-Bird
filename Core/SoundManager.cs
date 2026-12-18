using System;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Runtime.InteropServices;
using System.Text;

namespace Flappy_Bird.Core
{
    /// <summary>
    /// Менеджер звуков: фон через SoundPlayer (масштабируется по громкости), эффекты через MCI.
    /// </summary>
    public class SoundManager
    {
        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(string cmd, StringBuilder buffer, int bufferSize, IntPtr hwnd);

        private readonly string _soundsDir;
        private byte[] _bgmRaw;
        private SoundPlayer _bgm;
        private bool _bgmPlaying;

        private int _volume = 80;

        /// <summary>Громкость 0-100 (0 — выкл).</summary>
        public int Volume
        {
            get => _volume;
            set
            {
                _volume = Math.Max(0, Math.Min(100, value));
                ReloadBgm();
            }
        }

        public SoundManager()
        {
            _soundsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds");
            string bgmPath = Path.Combine(_soundsDir, "bgm.wav");
            if (File.Exists(bgmPath))
            {
                try
                {
                    _bgmRaw = File.ReadAllBytes(bgmPath);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Ошибка чтения bgm: {ex.Message}");
                }
            }
            else
            {
                Debug.WriteLine($"bgm.wav не найден: {bgmPath}");
            }
        }

        private void ReloadBgm()
        {
            if (_bgmRaw == null) return;

            bool wasPlaying = _bgmPlaying;
            StopBgm();

            try
            {
                float factor = (_volume / 100f) * 0.35f; // фон тише эффектов
                byte[] quiet = ScaleWavVolume(_bgmRaw, factor);
                var ms = new MemoryStream(quiet);
                _bgm = new SoundPlayer(ms);
                _bgm.Load();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка перезагрузки bgm: {ex.Message}");
                _bgm = null;
            }

            if (wasPlaying && _volume > 0)
                StartBgm();
        }

        /// <summary>Запуск фоновой музыки.</summary>
        public void StartBgm()
        {
            if (_bgm == null || _volume <= 0 || _bgmPlaying) return;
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

        /// <summary>Применяет новую громкость (перезагрузка фона).</summary>
        public void ApplyBgmVolume()
        {
            ReloadBgm();
        }

        /// <summary>Звук взмаха крыльев.</summary>
        public void PlayFlap() => PlayEffect("flap.wav");

        /// <summary>Звук прохождения трубы / сбора монеты.</summary>
        public void PlayScore() => PlayEffect("score.wav");

        /// <summary>Звук удара при проигрыше.</summary>
        public void PlayHit() => PlayEffect("hit.wav");

        private void PlayEffect(string fileName)
        {
            if (_volume <= 0) return;
            string path = Path.Combine(_soundsDir, fileName);
            if (!File.Exists(path)) return;

            try
            {
                Mci("close sfx");
                int open = Mci($"open \"{path}\" type waveaudio alias sfx");
                if (open != 0) return;

                // MCI громкость: 0..1000 (Volume 0..100 → 0..1000)
                Mci($"setaudio sfx volume to {_volume * 10}");
                Mci("play sfx from 0");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Ошибка эффекта {fileName}: {ex.Message}");
            }
        }

        private static byte[] ScaleWavVolume(byte[] wav, float factor)
        {
            if (factor >= 1f) return wav;

            byte[] result = (byte[])wav.Clone();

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