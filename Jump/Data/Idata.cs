using Global;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public interface Idata
    {

        public Springer springer { get; set; }
        public Task WriteToFile(ConcurrentQueue<Record> que);
        public void WriteJumperToFile();
    }
}
