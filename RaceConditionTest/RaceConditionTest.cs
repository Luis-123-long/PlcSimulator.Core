using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaceConditionTest
{
    class RaceConditionTest
    {
        // 共享资源：一个线程安全的 ConcurrentQueue  
        private static ConcurrentQueue<int> sharedCollection = new ConcurrentQueue<int>();

        public static async Task RunExperiment()
        {
            Console.WriteLine("=== 开始并发压力测试 ===");

            // 1. 准备 100 个任务 (模拟 100 台设备)  
            List<Task> deviceTasks = new List<Task>();

            for (int i = 0; i < 100; i++)
            {
                // 启动 100 个线程并行运行  
                deviceTasks.Add(Task.Run(() => SimulateDeviceWork()));
            }

            // 2. 等待所有设备完成工作  
            await Task.WhenAll(deviceTasks);

            // 3. 验收结果  
            Console.WriteLine($"预期数据量: 100,000");
            Console.WriteLine($"实际存储量: {sharedCollection.Count}");

            if (sharedCollection.Count < 100000)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ 发生严重事故：数据丢失 (Race Condition)！");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✅ 数据完整！");
            }
            Console.ResetColor();
        }

        // 模拟每台设备的工作  
        static void SimulateDeviceWork()
        {
            for (int i = 0; i < 1000; i++)
            {
                // 使用线程安全的 Enqueue 方法添加数据  
                sharedCollection.Enqueue(i);
            }
        }
    }

}
