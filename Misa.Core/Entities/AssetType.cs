using Misa.Core.MISAAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Entities
{
    [TableAttribute("asset_type")]
    public class AssetType : AuditInfo
    {
        /// <summary>
        /// Id loại tài sản
        /// </summary>
        [ColumnNameAttribute("asset_type_id")]
        [PrimaryKey]
        public Guid AssetTypeId { get; set; }

        /// <summary>
        /// Mã loại tài sản
        /// </summary>
        [ColumnNameAttribute("asset_type_code")]
        [UniqueAttribute("Mã loại tài sản")]
        public string AssetTypeCode { get; set; }

        /// <summary>
        /// Tên loại tài sản
        /// </summary>
        [ColumnNameAttribute("asset_type_name")]
        public string AssetTypeName { get; set; }

        /// <summary>
        /// Số năm sử dụng
        /// </summary>
        [ColumnNameAttribute("useful_life_years")]
        public int UsefulLifeYears { get; set; }

        /// <summary>
        /// Tỷ lệ hao mòn %
        /// </summary>
        [ColumnNameAttribute("depreciation_rate_pct")]
        public decimal DepreciationRatePct { get; set; }
    }
}
