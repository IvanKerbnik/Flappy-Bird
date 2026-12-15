using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flappy_Bird.Models
{
    /// <summary>
    /// Труба-препятствие спроемом.
    /// </summary>
    public class Pipe
    {
        /// <summary>Координата Х трубы.</summary>
        public float X { get; set; }

        /// <summary>Верхняя граница проема.</summary>
        public float GapY { get; set; }

        /// <summary>Ширина трубы.</summary>
        public float Width { get; set; } = 60f;

        /// <summary>Высота проема.</summary>
        public float GapHeight { get; set; } = 160f;

        /// <summary>Пройдена ли труба (для очков).</summary>
        public bool Passed { get; set; } = false;
    }
}
