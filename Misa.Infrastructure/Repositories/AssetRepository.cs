using Dapper;
using Microsoft.Extensions.Configuration;
using Misa.Core.Dtos.Asset;
using Misa.Core.Entities;
using Misa.Core.Exceptions;
using Misa.Core.Interfaces.Repositories;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Infrastructure.Repositories
{
    public class AssetRepository : BaseRepository<Asset>, IAssetRepository
    {
        public AssetRepository(IConfiguration configuration) : base(configuration)
        {
        }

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
        public AssetPagedResult GetAllDto(string? q, string? departmentCode, string? assetTypeCode, int? pageNumber, int? pageSize)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                using (var multi = connection.QueryMultiple(
                    "proc_get_all_assets",
                    new
                    {
                        p_query = q,
                        p_department_code = departmentCode,
                        p_asset_type_code = assetTypeCode,
                        p_page_number = pageNumber,
                        p_page_size = pageSize
                    },
                    commandType: CommandType.StoredProcedure
                ))
                {
                    var data = multi.Read<AssetDto>().ToList();
                    var totals = multi.ReadSingleOrDefault<AssetPagedResult>();

                    return new AssetPagedResult
                    {
                        Data = data,
                        TotalRecords = totals.TotalRecords,
                        QuantityTotal = totals.QuantityTotal,
                        PriceTotal = totals.PriceTotal,
                        AnnualDepreciationTotal = totals.AnnualDepreciationTotal,
                        RemainingValueTotal = totals.RemainingValueTotal

                    };
                }
            }
        }

        /// <summary>
        /// Override InsertAsync - Tự động tính annual_depreciation trước khi lưu
        /// Công thức: annual_depreciation = original_cost × depreciation_rate_pct / 100
        /// </summary>
        /// <param name="entity">Asset cần thêm</param>
        /// <returns>Số bản ghi bị ảnh hưởng</returns>
        /// CreatedBy: tanph (18/11/2025)
        public override async Task<int> InsertAsync(Asset entity)
        {
            // 1. Lấy AssetType để lấy depreciation_rate_pct
            var assetType = await GetAssetTypeByAssetAsync(entity.AssetTypeId);
            if (assetType == null)
            {
                throw new ValidateException("Loại tài sản không tồn tại");
            }

            // 2. Tính annual_depreciation = original_cost × depreciation_rate_pct / 100
            entity.AnnualDepreciation = entity.OriginalCost * assetType.DepreciationRatePct / 100;

            // 3. Gọi base.InsertAsync (có CheckCodeExistAsync và INSERT SQL)
            return await base.InsertAsync(entity);
        }

        /// <summary>
        /// Override UpdateAsync - Tự động tính annual_depreciation trước khi cập nhật
        /// Công thức: annual_depreciation = original_cost × depreciation_rate_pct / 100
        /// </summary>
        /// <param name="entity">Asset cần cập nhật</param>
        /// <param name="id">Id của Asset</param>
        /// <returns>Số bản ghi bị ảnh hưởng</returns>
        /// CreatedBy: tanph (18/11/2025)
        public override async Task<int> UpdateAsync(Asset entity, Guid id)
        {
            // 1. Lấy AssetType để lấy depreciation_rate_pct
            var assetType = await GetAssetTypeByAssetAsync(entity.AssetTypeId);
            if (assetType == null)
            {
                throw new ValidateException("Loại tài sản không tồn tại");
            }

            // 2. Tính annual_depreciation = original_cost × depreciation_rate_pct / 100
            entity.AnnualDepreciation = entity.OriginalCost * assetType.DepreciationRatePct / 100;

            // 3. Gọi base.UpdateAsync (có CheckCodeExistAsync và UPDATE SQL)
            return await base.UpdateAsync(entity, id);
        }

        /// <summary>
        /// Lấy 1 tài sản theo DTO
        /// </summary>
        /// <param name="assetId">Id tài sản</param>
        /// <param name="mode">Mode lấy dữ liệu (duplicate hoặc null)</param>
        /// <returns>Tài sản theo DTO</returns>
        /// CreatedBy: tanph (16/11/2025)
        public async Task<AssetDto> GetAssetDto(Guid assetId, string mode)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                var data = connection.Query<AssetDto>(
                    "proc_get_asset_by_id",
                    new { p_asset_id = assetId },
                    commandType: CommandType.StoredProcedure
                ).FirstOrDefault();

                if (data == null)
                {
                    return null;
                }

                // Nếu mode là duplicate thì tự động generate mã mới
                if (mode == "duplicate")
                {
                    var newCode = await GenerateNewCode();
                    data.AssetCode = newCode;
                }

                return data;
            }
        }

        /// <summary>
        /// Lấy AssetType theo Id (async)
        /// </summary>
        /// <param name="assetTypeId">Id loại tài sản</param>
        /// <returns>AssetType</returns>
        /// CreatedBy: tanph (18/11/2025)
        public async Task<AssetType> GetAssetTypeByAssetAsync(Guid assetTypeId)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                var data = await connection.QueryAsync<AssetType>(
                    "proc_get_asset_type_by_id",
                    new { p_asset_type_id = assetTypeId },
                    commandType: CommandType.StoredProcedure
                );

                return data.FirstOrDefault();
            }
        }
    }
}
