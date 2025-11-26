using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.MISAAttributes
{
    /// <summary>
    /// Dùng để đánh dấu tiền tố của mã tài sản
    /// </summary>
    /// CreatedBy: tanph (16/11/2025)
    public class PrefixAttribute : Attribute
    {
        public string Name { get; set; }
        public PrefixAttribute(string name)
        {
            Name = name;
        }
    }
}
