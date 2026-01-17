using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace PlcSimulator.Core
{
    public static class EnumExtensions
    {
        // 
        public static string GetDeviceInfo(this Enum value)
        {
            // 1. 获取枚举值的“类型信息” (Type)
            // 比如：value 是 Temp_Core_Zone1，它的 Type 就是 PlcSignals
            Type type = value.GetType();

            // 2.获取该枚举值对应的 “字段信息”(FieldID)
            // 也就是去PlcSignals里面去找Temp_core_Zone1
            FieldInfo field = type.GetField(value.ToString());

            // 3.核心：看这个字段上面有没有贴上DeviceInfoAttribute 这个贴纸
            // GetCustomAttribute 是反射的关键方法
            var attribute = field.GetCustomAttribute<DeviceInfoAttribute>();

            if(attribute != null)
            {
                // 如果有单位就加上括号 ，如果没有就不加
                string unitpart = string.IsNullOrEmpty(attribute.Unit) ? "" : $"({attribute.Unit})";
                return $"{attribute.Name}{attribute.Unit}";
            }

            return value.ToString();






        }
    }
}
