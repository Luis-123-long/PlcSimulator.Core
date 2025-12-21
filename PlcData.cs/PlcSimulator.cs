using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlcSimulator.core
{
    public class PlcSimulator
    {
        // 定义两个事件
        // EventHandler<T> 是 .NET 提供的标准泛型委托，省去了自定义 delegate 的麻烦
        public event EventHandler<PlcDataEventArgs<int>> OnIntDataGenerated = delegate { };
        public event EventHandler<PlcDataEventArgs<float>> OnFloatDataGenerated = delegate { };

        //模拟运行
        public async Task StartAsync()
        {
            Random random = new Random();

            while (true)
            {
                int intValue = random.Next(100, 200);
                var intData = new PlcDataer<int>("D100", intValue);

                OnIntDataGenerated?.Invoke(this, new PlcDataEventArgs<int>(intData));

                // 2. 模拟产生 float 数据 (如温度)
                // NextDouble 生成 0.0-1.0，放大 50 倍模拟温度
                float floatVal = (float)(random.NextDouble() * 50.0);
                var floatData = new PlcDataer<float>("T1", floatVal);

                // 触发浮点数事件...
                OnFloatDataGenerated?.Invoke(this, new PlcDataEventArgs<float>(floatData));

                // 休息 1 秒，模拟采样频率
                await Task.Delay(1000);
            }
        }
    }
}
