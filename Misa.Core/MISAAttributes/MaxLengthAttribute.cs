using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.MISAAttributes
{
    /// <summary>
    /// Custom attribute giới hạn độ dài ký tự của thuộc tính
    /// </summary>
    /// CreatedBy: tanph (20/11/2025)
    [AttributeUsage(AttributeTargets.Property)]
    public class MaxLengthAttribute : Attribute
    {
        public string Name { get; set; }
        public int Length { get; set; }

        public MaxLengthAttribute(int length, string name)
        {
            Length = length;
            Name = name;
        }
    }
}
