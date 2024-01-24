using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public interface ISpringer
    {
        public event Action<bool> ParachuteToLate;
        public event Action<double> HeightChange;
        public event Action<double> SpeedChange;
        public string Name { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }
        public DateTime Time { get; set; }
        public bool Open { get; set; }
    }
}
