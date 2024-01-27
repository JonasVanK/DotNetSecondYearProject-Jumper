using Data;
using Global;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class LogicImplementation : ISpringer
    {
        Idata dataLaag;
        public int PlayHeight { get; set; }

        public double TerminalVelocity { get; set; }
        public Springer springer { get; set; }
        public double Acceleration { get; set; }
        public double CurrentHeight { get; set; }
        public double Speed { get; set; }
        public double Density { get; set; }
        public DateTime Time { get; set; }
        private ConcurrentQueue<Record> que;
        private CancellationTokenSource cancelToken;

        public event Action ParachuteToLate;
        public event Action<double> HeightChange;
        public event Action<double> SpeedChange;
        public event Action HitGround;
        public event Action ParachuteOnTime;
        public event Action<DateTime> TimeChange;
        public LogicImplementation(Idata data)
        {
            this.dataLaag = data;
            que = new ConcurrentQueue<Record>();
            cancelToken = new CancellationTokenSource();
        }

        public void Fall()
        {
            if (Speed == TerminalVelocity || Speed < TerminalVelocity && Speed + Acceleration*0.01 > TerminalVelocity)
            {
                Speed = TerminalVelocity;
            }
            else if (Speed > TerminalVelocity)
            {
                speedCalc operation = new speedCalc(Slower);
                Speed = operation(Speed, Acceleration);
            } 
            else
            {
                speedCalc operation = new speedCalc(Faster);
                Speed = operation(Speed, Acceleration);
            }
            CurrentHeight += Speed / 100;
            Time = Time.AddMilliseconds(10);
            if (CurrentHeight >= springer.Height)
            {
                if (Speed > 12.5)
                {
                    ParachuteToLate?.Invoke();
                } else
                {
                    ParachuteOnTime?.Invoke();
                }
                CurrentHeight = springer.Height;
                Speed = 0;
                TimeChange?.Invoke(Time);
                HitGround?.Invoke();
                HeightChange?.Invoke((double)springer.Height - CurrentHeight);
                SpeedChange?.Invoke(Speed);
                Abort();
            } else
            {
                TimeChange?.Invoke(Time);
                HeightChange?.Invoke((double)springer.Height - CurrentHeight);
                SpeedChange?.Invoke(Speed);
            }
            Record record = new Record();
            record.height = springer.Height - CurrentHeight;
            record.Speed = Speed;
            record.time = Time - springer.Time;
            que.Enqueue(record);
        }
        public async void WriteToFile()
        {
            
                var token = cancelToken.Token;
                await Task.Run(() =>
                {
                    while (que.Count > 0 || !token.IsCancellationRequested)
                    {
                        dataLaag.WriteToFile(que);
                    }
                }, token);
            
        }
        public void FormulaTerminalVelocity()
        {
            if (!springer.Open)
            {
                TerminalVelocity = Math.Sqrt(2.TopTermalV(springer.Weight,Acceleration) / (Density * 0.30 * 0.8));
            }else
            {
                TerminalVelocity = Math.Sqrt(2.TopTermalV(springer.Weight, Acceleration) / (Density * 100 * 1.5));
            }
            
        }
        public void AddSpringer()
        {
            dataLaag.springer = springer;
            dataLaag.WriteJumperToFile();
        }
        public static double Faster(double Speed, double Accelar)
        {
            return Speed + (Accelar * 0.01);
        }
        public static double Slower(double Speed, double Accelar)
        {
            return Speed - (Accelar * 0.01);
        }

        public void Abort()
        {
            cancelToken.Cancel();
        }
    }
}
