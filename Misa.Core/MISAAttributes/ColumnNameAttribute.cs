using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.MISAAttributes
{
    public class ColumnNameAttribute : Attribute
    {
        /// <summary>
        /// Hiển thị tên cột trong database tương ứng với thuộc tính của class entity
        /// </summary>
        /// CreatedBy: tanph(16/11/2025)
        public string ColumnName { get; set; }
        public ColumnNameAttribute(string name)
        {
            ColumnName = name;
        }
    }
}
