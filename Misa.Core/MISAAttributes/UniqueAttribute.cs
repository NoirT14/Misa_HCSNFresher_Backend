using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.MISAAttributes
{
    public class UniqueAttribute : Attribute
    {
        public string Name { get; set; }
        public UniqueAttribute(string name)
        {
            Name = name;
        }
    }
}
