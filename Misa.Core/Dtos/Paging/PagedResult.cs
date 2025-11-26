using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Dtos.Paging
{
    public class PagedResult<T>
    {
        /// <summary>
        /// Dữ liệu danh sách phân trang
        /// </summary>
        public IEnumerable<T> Data { get; set; } = new List<T>();

        /// <summary>
        /// Tổng số tất cả bản ghi
        /// </summary>
        public int TotalRecords { get; set; }
    }
}
