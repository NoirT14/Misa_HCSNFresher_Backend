using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.MISAAttributes
{
    public class TableAttribute : Attribute
    {
        /// <summary>
        /// Attribute dùng để gán tên bảng trong database cho class entity.
        /// Mapping giữa tên class trong code và tên bảng trong DB.
        /// </summary>
        /// CreatedBy: tanph (16/11/2025)
        public string TableName { get; set; }
        public TableAttribute(string name)
        {
            TableName = name;
        }
    }
}
