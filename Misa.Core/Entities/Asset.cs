using Misa.Core.MISAAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Entities
{
    [TableAttribute("asset")]
    public class Asset : AuditInfo
    {
        /// <summary>
        /// Id tài sản
        /// </summary>
        [ColumnNameAttribute("asset_id")]
        [PrimaryKey]
        public Guid AssetId { get; set; }

        /// <summary>
        /// Mã tài sản
        /// </summary>
        [ColumnNameAttribute("asset_code")]
        [NotEmptyAttribute("Mã tài sản")]
        [UniqueAttribute("Mã tài sản")]
        [PrefixAttribute("TS")]
        [MaxLengthAttribute(50, "Mã tài sản")]
        public string AssetCode { get; set; }

        /// <summary>
        /// Tên tài sản
        /// </summary>
        [ColumnNameAttribute("asset_name")]
        [NotEmptyAttribute("Tên tài sản")]
        [MaxLengthAttribute(100, "Tên tài sản")]
        public string AssetName { get; set; }

        /// <summary>
        /// Ngày mua
        /// </summary>
        [ColumnNameAttribute("purchase_date")]
        [NotEmptyAttribute("Ngày mua")]
        public DateTime PurchaseDate { get; set; }

        /// <summary>
        /// Ngày bắt đầu sử dụng
        /// </summary>
        [ColumnNameAttribute("start_date")]
        [NotEmptyAttribute("Ngày bắt đầu sử dụng")]
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Số lượng
        /// </summary>
        [ColumnNameAttribute("quantity")]
        [NotEmptyAttribute("Số lượng")]
        public int Quantity { get; set; }

        /// <summary>
        /// Nguyên giá
        /// </summary>
        [ColumnNameAttribute("original_cost")]
        [NotEmptyAttribute("Nguyên giá")]
        public decimal OriginalCost { get; set; }

        /// <summary>
        /// Giá trị hao mòn
        /// </summary>
        [ColumnNameAttribute("annual_depreciation")]
        public decimal AnnualDepreciation { get; set; }

        /// <summary>
        /// ID bộ phận sử dụng
        /// </summary>
        [ColumnNameAttribute("department_id")]
        [NotEmptyAttribute("Bộ phận sử dụng")]
        public Guid DepartmentId { get; set; }

        /// <summary>
        /// Id loại tài sản
        /// </summary>
        [ColumnNameAttribute("asset_type_id")]
        [NotEmptyAttribute("Loại tài sản")]
        public Guid AssetTypeId { get; set; }
    }
}
