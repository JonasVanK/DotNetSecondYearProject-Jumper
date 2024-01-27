using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Global
{
    public static class Extension
    {
        public static double TopTermalV(this int i, double weight, double accelaration)
        {
            return i * weight * accelaration;
        }
    }
}
