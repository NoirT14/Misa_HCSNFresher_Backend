using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.MISAAttributes
{
    /// <summary>
    /// Custom attribute dùng đánh giấu thuộc tính không được để trống
    /// </summary>
    /// CreatedBy: tanph (16/11/2025)
    [AttributeUsage(AttributeTargets.Property)]
    public class NotEmptyAttribute : Attribute
    {
        public string Name { get; set; }
        public NotEmptyAttribute(string name)
        {
            Name = name;
        }
    }
}
