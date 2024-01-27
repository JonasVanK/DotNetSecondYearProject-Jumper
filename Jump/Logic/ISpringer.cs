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
        public event Action ParachuteToLate;
        public event Action ParachuteOnTime;
        public event Action<double> HeightChange;
        public event Action<double> SpeedChange;
        public event Action<DateTime> TimeChange;
        public event Action HitGround;
        public Springer springer { get; set;}
        public DateTime Time {  get; set;}
        public int PlayHeight { get; set; }
        public double Acceleration { get; set; }
        public double TerminalVelocity { get; }
        public double Density { get; set; }
        public void Fall();
        public void Abort();
        public void FormulaTerminalVelocity();
        public void AddSpringer();
        public void WriteToFile();
    }
}
