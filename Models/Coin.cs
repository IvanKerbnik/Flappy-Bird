using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flappy_Bird.Models
{
    /// <summary>
    /// Собираемый предмет: монета или щит.
    /// </summary>
    public class Coin
    {
        /// <summary>Координата X.</summary>
        public float X {  get; set; }

        /// <summary>Координата Y.</summary>
        public float Y { get; set; }

        /// <summary>Радиус.</summary>
        public float Rarius { get; set; } = 12f;

        /// <summary>Является ли щитом.</summary>
        public bool IsShied { get; set; } = false;
    }
}
