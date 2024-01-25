using Global;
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
        public Springer springer { get; set;}
        public int PlayHeight { get; set; }
        public double Acceleration { get; set; }
        public double TerminalVelocity { get; }
        public void Fall();
        public void FormulaTerminalVelocity();
    }
}
