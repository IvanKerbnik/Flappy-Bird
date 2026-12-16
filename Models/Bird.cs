using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Flappy_Bird.Models
{
    /// <summary>
    /// Птиица с физикой полета и углом наклона.
    /// </summary>
    public class Bird
    {
        /// <summary>Координата X.</summary>
        public float X { get; set; }

        /// <summary>Координата Y</summary>
        public float Y { get; set; }

        /// <summary>Вертикальная скорость.</summary>
        public float VelocityY { get; set; }

        /// <summary>Радиус птицы.</summary>
        public float BaseRadius { get; set; } = 16f;

        /// <summary>Текущий радиус (с учетом уменьшения).</summary>
        public float Radius => BaseRadius * Scale;

        /// <summary>Масштаб.</summary>
        public float Scale { get; set; } = 1.0f;

        /// <summary>Угол наклона в градусах.</summary>
        public float Angle { get; set; } = 0f;

        /// <summary>Флаг наличия щита.</summary>
        public bool HasShied { get; set; } = false;

        /// <summary>Таймер щита в секундах.</summary>
        public float ShiedTimer { get; set; } = 0f;

        /// <summary>Таймер уменьшения.</summary>
        public float SmallTimer { get; set; } = 0f;

        /// <summary>Фаза анимации крыла.</summary>
        public int WingPhase { get; set; } = 0;

        /// <summary>Таймер анимации крыла.</summary>
        public float WingTimer { get; set; } = 0f;

        /// <summary>
        /// Импульс подбрасывания вверх.
        /// </summary>
        /// <param name="impulse">Сила.</param>
        public void Flap(float impulse = -350f)
        {
            VelocityY = impulse;
            Angle = -25f;
            WingPhase = 1;
            WingTimer = 0.1f;
        }
    }
}
