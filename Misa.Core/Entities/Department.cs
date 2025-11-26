using Misa.Core.MISAAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Entities
{
    [TableAttribute("Department")]
    public class Department
    {
        /// <summary>
        /// Id bộ phận
        /// </summary>
        [ColumnNameAttribute("department_id")]
        [PrimaryKey]
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Mã bộ phận
        /// </summary>
        [ColumnNameAttribute("department_code")]
        [UniqueAttribute("Mã bộ phận")]
        public string DepartmentCode { get; set; }

        /// <summary>
        /// Tên bộ phận
        /// </summary>
        [ColumnNameAttribute("department_name")]
        [NotEmptyAttribute("Tên bộ phận")]
        public string DepartmentName { get; set; }
    }
}
