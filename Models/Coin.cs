using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flappy_Bird.Models
{
    /// <summary>Тип бонуса.</summary>
    public enum BonusType
    {
        /// <summary>Монета.</summary>
        Coin,

        /// <summary>Щит.</summary>
        Shield,

        /// <summary>Уменьшение.</summary>
        Small
    }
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

        /// <summary>Тип бонуса.</summary>
        public BonusType Type { get; set; } = BonusType.Coin;
    }
}
