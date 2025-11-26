using Misa.Core.Dtos.Asset;
using Misa.Core.Entities;
using Misa.Core.Exceptions;
using Misa.Core.Interfaces.Repositories;
using Misa.Core.Interfaces.Services;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Services
{
    public class AssetService : BaseService<Asset>, IAssetService
    {
        private readonly IAssetRepository _assetRepository;

        public AssetService(IAssetRepository assetRepository) : base(assetRepository)
        {
            _assetRepository = assetRepository;
        }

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
        public AssetPagedResult GetAllDto(string? q, string? departmentCode, string? assetTypeCode, int? pageNumber, int? pageSize)
        {
            return _assetRepository.GetAllDto(q, departmentCode, assetTypeCode, pageNumber, pageSize);
        }

        /// <summary>
        /// Lấy 1 tài sản theo DTO
        /// </summary>
        /// <param name="assetId">Id tài sản</param>
        /// <param name="mode">Mode lấy dữ liệu (duplicate hoặc null)</param>
        /// <returns>Tài sản theo DTO</returns>
        /// CreatedBy: tanph (16/11/2025)
        /// ModifiedBy: tanph (20/11/2025) - Đổi sang async để support auto gen code
        public async Task<AssetDto> GetAssetDto(Guid assetId, string mode)
        {
            var assetDto = await _assetRepository.GetAssetDto(assetId, mode);
            if (assetDto == null)
            {
                throw new NotFoundException($"Không tìm thấy tài sản");
            }
            return assetDto;
        }

        /// <summary>
        /// Export danh sách tài sản ra file Excel
        /// </summary>
        /// <param name="q">Từ khóa tìm kiếm</param>
        /// <param name="departmentCode">Mã bộ phận cần lọc</param>
        /// <param name="assetTypeCode">Mã loại tài sản cần lọc</param>
        /// <returns>Byte array của file Excel</returns>
        /// CreatedBy: tanph (22/11/2025)
        public byte[] ExportToExcel(string? q, string? departmentCode, string? assetTypeCode)
        {
            // Set license context cho EPPlus (bắt buộc từ version 5.0+)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            // Lấy toàn bộ dữ liệu (không phân trang) - dùng pageSize lớn thay vì null
            var result = _assetRepository.GetAllDto(q, departmentCode, assetTypeCode, 1, 999999);
            var assets = result.Data;

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Danh sách tài sản");

                // Header row
                worksheet.Cells[1, 1].Value = "STT";
                worksheet.Cells[1, 2].Value = "Mã tài sản";
                worksheet.Cells[1, 3].Value = "Tên tài sản";
                worksheet.Cells[1, 4].Value = "Loại tài sản";
                worksheet.Cells[1, 5].Value = "Bộ phận sử dụng";
                worksheet.Cells[1, 6].Value = "Số lượng";
                worksheet.Cells[1, 7].Value = "Nguyên giá";
                worksheet.Cells[1, 8].Value = "Hao mòn năm";
                worksheet.Cells[1, 9].Value = "Giá trị còn lại";

                // Style cho header
                using (var range = worksheet.Cells[1, 1, 1, 9])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(217, 225, 242));
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                }

                // Data rows
                int row = 2;
                int stt = 1;
                foreach (var asset in assets)
                {
                    worksheet.Cells[row, 1].Value = stt++;
                    worksheet.Cells[row, 2].Value = asset.AssetCode;
                    worksheet.Cells[row, 3].Value = asset.AssetName;
                    worksheet.Cells[row, 4].Value = asset.AssetTypeName;
                    worksheet.Cells[row, 5].Value = asset.DepartmentName;
                    worksheet.Cells[row, 6].Value = asset.Quantity;
                    worksheet.Cells[row, 7].Value = asset.OriginalCost;
                    worksheet.Cells[row, 8].Value = asset.AnnualDepreciation;
                    worksheet.Cells[row, 9].Value = asset.ResidualValue;

                    // Format number columns
                    worksheet.Cells[row, 6].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[row, 7].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[row, 8].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[row, 9].Style.Numberformat.Format = "#,##0";

                    // Align
                    worksheet.Cells[row, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    worksheet.Cells[row, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    worksheet.Cells[row, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    worksheet.Cells[row, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    worksheet.Cells[row, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                    row++;
                }

                // Dòng tổng
                if (assets.Any())
                {
                    worksheet.Cells[row, 1].Value = "Tổng:";
                    worksheet.Cells[row, 6].Value = result.QuantityTotal;
                    worksheet.Cells[row, 7].Value = result.PriceTotal;
                    worksheet.Cells[row, 8].Value = result.AnnualDepreciationTotal;
                    worksheet.Cells[row, 9].Value = result.RemainingValueTotal;

                    // Style cho dòng tổng
                    using (var range = worksheet.Cells[row, 1, row, 9])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(242, 242, 242));
                    }

                    worksheet.Cells[row, 6].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[row, 7].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[row, 8].Style.Numberformat.Format = "#,##0";
                    worksheet.Cells[row, 9].Style.Numberformat.Format = "#,##0";

                    worksheet.Cells[row, 6].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    worksheet.Cells[row, 7].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    worksheet.Cells[row, 8].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    worksheet.Cells[row, 9].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                }

                // Auto-fit columns
                worksheet.Column(1).Width = 10;  // STT
                worksheet.Column(2).Width = 15;  // Mã tài sản
                worksheet.Column(3).Width = 30;  // Tên tài sản
                worksheet.Column(4).Width = 20;  // Loại tài sản
                worksheet.Column(5).Width = 25;  // Bộ phận
                worksheet.Column(6).Width = 12;  // Số lượng
                worksheet.Column(7).Width = 18;  // Nguyên giá
                worksheet.Column(8).Width = 18;  // Hao mòn năm
                worksheet.Column(9).Width = 18;  // Giá trị còn lại

                return package.GetAsByteArray();
            }
        }
    }
}
