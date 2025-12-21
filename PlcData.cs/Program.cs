using PlcSimulator.core;


// --- 这里是隐式的 Main 函数开始 ---

Console.WriteLine("=== 工控上位机模拟系统启动 (.NET 8 模式) ===");

// 1. 实例化设备
var myPlc = new PlcSimulator.core.PlcSimulator(); // 明确指定命名空间以避免歧义

// 2. 接线 (订阅事件)
// 注意：这里不需要 new EventHandler，直接放函数名
myPlc.OnIntDataGenerated += ShowIntData;
myPlc.OnFloatDataGenerated += ShowFloatData;

// 3. 启动设备
Console.WriteLine("正在启动数据采集...");
await myPlc.StartAsync();

// --- 隐式的 Main 函数结束 ---

// --- 下面是本地函数 (Local Functions) ---
void ShowIntData(object sender, PlcDataEventArgs<int> e)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"[产量数据] {e.Data}");
    Console.ResetColor();
}

void ShowFloatData(object sender, PlcDataEventArgs<float> e)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"[温度数据] {e.Data}");

    if (e.Data.Value > 40.0f)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("   >>> 警告：温度过高！");
    }
    Console.ResetColor();
}
