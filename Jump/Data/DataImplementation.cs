using Global;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class DataImplementation : Idata
    {

        public List<Record> records { get; set; }
        public Springer Springer { get; set; }


        public void WriteToFile(Record record)
        {

        }
    }
}
