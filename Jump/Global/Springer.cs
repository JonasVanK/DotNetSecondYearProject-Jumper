using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Global
{
    public class Springer
    {
        public string Name { get; set; }
        public int Height { get; set; }
        public double Weight { get; set; }
        public DateTime Time { get; set; }
        public bool Open { get; set; }
        public Planeet planeet { get; set; }
        public override string ToString()
        {
            string paraOpen = "closed";
            if (Open)
            {
                paraOpen = "open";
            }
            return string.Format("{0} - {1}kg on {2} jumps from {3}m heigh on {4} - parachute is {5}", Name, Weight, planeet.ToString().ToLower(), Height, Time, paraOpen);
        }
    }
}
