using Misa.Core.MISAAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Entities
{
    public class AuditInfo
    {
        [ColumnNameAttribute("created_date")]
        public DateTime? CreatedDate { get; set; }

        [ColumnNameAttribute("created_by")]
        public string? CreatedBy { get; set; }

        [ColumnNameAttribute("modified_date")]
        public DateTime? ModifiedDate { get; set; }

        [ColumnNameAttribute("modified_by")]
        public string? ModifiedBy { get; set; }
    }
}
