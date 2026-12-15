using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public float Radius { get; set; } = 16f;

        /// <summary>Угол наклона в градусах.</summary>
        public float Angle { get; set; } = 0f;

        /// <summary>Флаг наличия щита.</summary>
        public bool HasShied { get; set; } = false;

        /// <summary>Таймер щита в секундах.</summary>
        public float ShiedTimer { get; set; } = 0f;

        /// <summary>
        /// Импульс подбрасывания вверх.
        /// </summary>
        public void Flap(float impulse = -350f)
        {
            VelocityY = impulse;
            Angle = -25f;
        }
    }
}
