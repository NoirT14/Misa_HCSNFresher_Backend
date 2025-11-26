using Misa.Core.Dtos.Asset;
using Misa.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Interfaces.Repositories
{
    public interface IAssetRepository : IBaseRepository<Asset>
    {
        /// <summary>
        /// Hàm lấy tất cả tài sản theo DTO và phân trang
        /// </summary>
        /// <param name="q">Từ khoá tìm kiếm</param>
        /// <param name="departmentCode">Mã bộ phận cần lọc</param>
        /// <param name="assetTypeCode">Mã loại tài sản cần lọc</param>
        /// <param name="pageNumber">Trang hiện tại</param>
        /// <param name="pageSize">Số bản ghi trên 1 trang</param>
        /// <returns>Tất cả tài sản theo điều kiện lọc, tìm kiếm và phân trang</returns>
        /// CreatedBy: tanph (16/11/2025)
        AssetPagedResult GetAllDto(string? q, string? departmentCode, string? assetTypeCode, int? pageNumber, int? pageSize);

        /// <summary>
        /// Lấy 1 tài sản theo DTO
        /// </summary>
        /// <param name="assetId">Id tài sản</param>
        /// <param name="mode">Mode lấy dữ liệu (duplicate hoặc null)</param>
        /// <returns>Tài sản theo DTO</returns>
        /// CreatedBy: tanph (16/11/2025)
        Task<AssetDto> GetAssetDto(Guid assetId, string mode);

        /// <summary>
        /// Xử lý lấy loại tài sản theo Id tài sản
        /// </summary>
        /// <param name="assetTypeId">Id loại tài sản</param>
        /// <returns>Loại tài sản</returns>
        /// CreatedBy: tanph (18/11/2025)
        Task<AssetType> GetAssetTypeByAssetAsync(Guid assetTypeId);

    }
}
