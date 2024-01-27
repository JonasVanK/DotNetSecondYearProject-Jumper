using Global;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class DataImplementation : Idata
    {

        public Springer springer { get; set; }

        public void WriteJumperToFile()
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "../../../../Data/dataJumpers/" + springer.Name + ".txt";
            try
            {
                using (StreamWriter writer = new StreamWriter(path))
                {
                    writer.WriteLine(springer);
                }
            } catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            
        }

        public async Task WriteToFile(ConcurrentQueue<Record> que)
        {
            que.TryDequeue(out var record);
            string path = AppDomain.CurrentDomain.BaseDirectory + "../../../../Data/dataJumpers/" + springer.Name + ".txt";
            if (!File.Exists(path))
            {
                return;
            }
            if (record == null)
            {
                return;
            }

            await Task.Run(() =>
            {
                try
                {

                    using (StreamWriter writer = new StreamWriter(path, true))
                    {
                        writer.WriteLine(record.ToString());
                        
                    }
                } catch (Exception ex)
                {
                    Console.WriteLine(ex.Message + record.time.ToString());
                }
                
            });
        }
    }
}
