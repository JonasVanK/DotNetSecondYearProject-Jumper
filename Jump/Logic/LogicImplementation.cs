using Data;
using Global;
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
        public int PlayHeight { get; set; }

        public double TerminalVelocity { get; set; }
        public Springer springer { get; set; }
        public double Acceleration { get; set; }
        public double CurrentHeight { get; set; }
        public double Speed { get; set; }

        public event Action<bool> ParachuteToLate;
        public event Action<double> HeightChange;
        public event Action<double> SpeedChange;

        public void Fall()
        {
            if (Speed == TerminalVelocity || Speed < TerminalVelocity && Speed + Acceleration*0.01 > TerminalVelocity)
            {
                Speed = TerminalVelocity;
            }
            else if (Speed > TerminalVelocity)
            {
                Speed = Speed - 3 * (Acceleration * 0.01);
            } 
            else
            {
                Speed = Speed + Acceleration * 0.01;
            }
            CurrentHeight += Speed / 100;
            HeightChange?.Invoke(CurrentHeight);
            SpeedChange?.Invoke(Speed);
        }

        public void FormulaTerminalVelocity()
        {
            if (!springer.Open)
            {
                TerminalVelocity = Math.Sqrt((2 * springer.Weight * Acceleration) / (1.025 * 1.8 * 0.30 * 0.8));
            }else
            {
                TerminalVelocity = Math.Sqrt((2 * springer.Weight * Acceleration) / (1.025 * 100 * 1.5));
            }
            
        }
    }
}
