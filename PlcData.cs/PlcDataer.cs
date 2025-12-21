using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlcSimulator.core
{
    public class PlcDataer<T>
    {

       
            public string Address { get; set; }

            //实际数值类型
            public T Value { get; set; }

            // 数据产生的时间戳
            public DateTime TimeStamp { get; private set; }

            public PlcDataer(string address, T value)
            {
                Address = address;
                Value = value;
                TimeStamp = DateTime.Now;
            }

            public override string ToString()
            {
                return $"[{TimeStamp:yyyy-MM-dd HH-mm-ss}] {Address} {Value:F1}";
            }
        

    }
}
