using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Global
{
    public class Record
    {
        public double Speed { get; set; }
        public double height {  get; set; }
        public TimeSpan time { get; set; }
        public override string ToString()
        {
            return string.Format("{0}m/s - {1}m heigh - {2} time in the jump", Speed.ToString(), height.ToString(), time.ToString());
        }
    }
}
