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
        public String Name { get; }

        public string Unit { get; }

        public DeviceInfoAttribute(string name, string unit = "")
        {
           Name = name;

        }

    }
}
