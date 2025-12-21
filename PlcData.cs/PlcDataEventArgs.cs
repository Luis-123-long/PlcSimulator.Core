using PlcSimulator.core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlcSimulator.core
{
    public class PlcDataEventArgs<T> : EventArgs
    {
        public PlcDataer<T> Data { get; }

        public PlcDataEventArgs(PlcDataer<T> dataer)
        {
            Data = dataer;
        }
    }
}
