using Misa.Core.Dtos.Asset;
using Misa.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Interfaces.Services
{
    public interface IAssetService : IBaseService<Asset>
    {
        /// <summary>
        /// Lấy tất cả tài sản theo DTO
        /// </summary>
        /// <param name="q">Từ khóa tìm kiếm</param>
        /// <param name="departmentCode">Mã bộ phận cần lọc</param>
        /// <param name="assetTypeCode">Mã loại tài sản cần lọc</param>
        /// <param name="pageNumber">Trang hiện tại</param>
        /// <param name="pageSize">Số bản ghi trên 1 trang</param>
        /// <returns>Danh sách tài sản theo DTO</returns>
        /// CreatedBy: tanph (16/11/2025)
        /// ModifiedBy: tanph (22/11/2025) - Fix filter to use CODE instead of NAME
        AssetPagedResult GetAllDto(string? q, string? departmentCode, string? assetTypeCode, int? pageNumber, int? pageSize);

        /// <summary>
        /// Lấy 1 tài sản theo DTO
        /// </summary>
        /// <param name="assetId">Id tài sản</param>
        /// <param name="mode">Mode lấy dữ liệu (duplicate hoặc null)</param>
        /// <returns>Tài sản theo DTO</returns>
        /// CreatedBy: tanph (16/11/2025)
        /// ModifiedBy: tanph (20/11/2025) - Đổi sang async để support auto gen code
        Task<AssetDto> GetAssetDto(Guid assetId, string mode);

        /// <summary>
        /// Export danh sách tài sản ra file Excel
        /// </summary>
        /// <param name="q">Từ khóa tìm kiếm</param>
        /// <param name="departmentCode">Mã bộ phận cần lọc</param>
        /// <param name="assetTypeCode">Mã loại tài sản cần lọc</param>
        /// <returns>Byte array của file Excel</returns>
        /// CreatedBy: tanph (22/11/2025)
        byte[] ExportToExcel(string? q, string? departmentCode, string? assetTypeCode);
    }
}
