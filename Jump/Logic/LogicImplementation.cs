using Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class LogicImplementation : ISpringer
    {
        Idata dataLaag;
        public LogicImplementation(Idata data)
        {
            this.dataLaag = data;
        }

        public string Name { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }
        public DateTime Time { get; set; }
        public bool Open { get; set; }

        public event Action<bool> ParachuteToLate;
        public event Action<double> HeightChange;
        public event Action<double> SpeedChange;
    }
}
