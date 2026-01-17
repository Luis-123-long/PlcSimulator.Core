using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using System.Reflection.Metadata;

namespace PlcSimulator.Core
{

    // Ensure the class derives from System.Attribute to fix CS0641
    [AttributeUsage(AttributeTargets.Field)]
    public class DeviceInfoAttribute : Attribute
    {
        // [AttributeUsage] 是一个“元特性”，用来规定我们的贴纸只能贴在“字段(Field)”上
        // 因为枚举的值本质上就是类的静态字段
        public String Name { get; }

        public string Unit { get; }

        // 构造函数 贴标签必须要写上中文名称
        public DeviceInfoAttribute(string name, string unit = "")
        {
           Name = name;
           Unit = unit;

        }

    }
}
