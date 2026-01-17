using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlcSimulator.Core
{
    public enum PlcSignals
    {
        [DeviceInfo("一号炉温度","°C")]
        Temp_Core_Zone1 = 100,

        [DeviceInfo("注塑机-生产计数", "pcs")]
        Production_Count = 200,

        [DeviceInfo("主电机-运行状态")]
        Motor_Status = 300

    }
}
