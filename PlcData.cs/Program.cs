using PlcSimulator.core;
using PlcSimulator.Core;
using System.Collections.Concurrent;


//// --- 这里是隐式的 Main 函数开始 ---

//Console.WriteLine("=== 工控上位机模拟系统启动 (.NET 8 模式) ===");

//// 1. 实例化设备
//var myPlc = new PlcSimulator.core.PlcSimulator(); // 明确指定命名空间以避免歧义

//// 2. 接线 (订阅事件)
//// 注意：这里不需要 new EventHandler，直接放函数名
//myPlc.OnIntDataGenerated += ShowIntData;
//myPlc.OnFloatDataGenerated += ShowFloatData;

//// 3. 启动设备
//Console.WriteLine("正在启动数据采集...");
//await myPlc.StartAsync();

//// --- 隐式的 Main 函数结束 ---

//// --- 下面是本地函数 (Local Functions) ---
//void ShowIntData(object sender, PlcDataEventArgs<int> e)
//{
//    Console.ForegroundColor = ConsoleColor.Green;
//    Console.WriteLine($"[产量数据] {e.Data}");
//    Console.ResetColor();
//}

//void ShowFloatData(object sender, PlcDataEventArgs<float> e)
//{
//    Console.ForegroundColor = ConsoleColor.Yellow;
//    Console.WriteLine($"[温度数据] {e.Data}");

//    if (e.Data.Value > 40.0f)
//    {
//        Console.ForegroundColor = ConsoleColor.Red;
//        Console.WriteLine("   >>> 警告：温度过高！");
//    }
//    Console.ResetColor();
//}


// 1. 造一个遥控器 (CTS)
CancellationTokenSource cts = new CancellationTokenSource();

// 1. 定义传送带
BlockingCollection<int> belt = new BlockingCollection<int>(100);

// 2. 启动消费者 (把返回的任务存到变量 consumerTask 里)
Task consumerTask = Task.Run(() => {
    foreach (var sushi in belt.GetConsumingEnumerable())
    {
        Console.WriteLine($"吃掉了: {sushi}");
        Thread.Sleep(50);
    }
});

// 3. 启动生产者 (把返回的任务存到变量 producerTask 里)
Task producerTask = Task.Run(async () => {
    int i = 0;
    while(!cts.Token.IsCancellationRequested)
    {
        belt.Add(i);
        Console.WriteLine($"做好了: {i}");
        i++;
        // 会导致延迟时间内不会停止下来导致发生事故
        //Thread.Sleep(20);

        await Task.Delay(1000, cts.Token);
    }

    Console.WriteLine("看到红灯 ，已经生产完了");
    belt.CompleteAdding();
   
});


// ==========================================
// 4. 模拟操作员操作
// ==========================================
Console.WriteLine("系统运行中... (3秒后自动急停)");
Thread.Sleep(3000); // 让它跑一会儿

Console.WriteLine("🔴 警告：操作员按下了急停按钮！");
cts.Cancel(); // <--- 按下按钮！红灯亮起！

// ==========================================
// 4. 关键修正：厂长必须等待所有任务完成！
// ==========================================;
// WaitAll 会卡住主线程，直到 生产者 和 消费者 都结束
try
{
    Task.WaitAll(producerTask, consumerTask);
}
catch (AggregateException e)
{
    // 如果任务是因为 Cancel 而抛出异常退出的，通常要在这里捕获
    Console.WriteLine("任务已取消。");
}

Console.WriteLine("安全停机。");
Console.ReadLine();







//// 测试反射读取
//Console.WriteLine("=== 测试元数据读取 ===");

//// 假设当前正在处理这个信号
//var signal = PlcSignals.Temp_Core_Zone1;

//// 魔法时刻：调用扩展方法
//// 虽然 Enum 本身没有 GetDeviceInfo 方法，但我们扩展了它！
//string name = signal.GetDeviceInfo();

//Console.WriteLine($"信号代码: {signal}"); // 输出: Temp_Core_Zone1
//Console.WriteLine($"人机界面显示: {name}");   // 输出: 1号炉-核心温度 (℃)