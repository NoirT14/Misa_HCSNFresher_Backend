using Microsoft.AspNetCore.Mvc;
using Misa.Core.Dtos.Asset;
using Misa.Core.Dtos.Response;
using Misa.Core.Entities;
using Misa.Core.Interfaces.Services;

namespace QuanLyTaiSan_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetController : BaseController<Asset>
    {
        private readonly IAssetService _assetService;
        
        public AssetController(IAssetService assetService) : base(assetService)
        {
            _assetService = assetService;
        }

        /// <summary>
        /// API lấy tất cả tài sản theo DTO
        /// </summary>
        /// <returns>Danh sách tài sản theo DTO</returns>
        /// CreatedBy: tanph (16/11/2025)
        [HttpGet("paging")]
        public IActionResult Get([FromQuery] string? q, [FromQuery] string? departmentCode, [FromQuery] string? assetTypeCode, [FromQuery] int? pageNumber = 1, [FromQuery] int? pageSize = 20)
        {
            var assets = _assetService.GetAllDto(q, departmentCode, assetTypeCode, pageNumber, pageSize);
            return Ok(ServiceResponse<object>.Ok(assets, "Lấy dữ liệu thành công"));
        }

        /// <summary>
        /// API lấy asset để duplicate - Tự động gen mã mới
        /// </summary>
        /// <param name="id">Id tài sản cần duplicate</param>
        /// <returns>AssetDto với mã tài sản mới</returns>
        /// CreatedBy: tanph (20/11/2025)
        [HttpGet("{id}/duplicate")]
        public async Task<IActionResult> GetForDuplicate(Guid id)
        {
            // Lấy AssetDto với mã mới tự động gen
            var assetDto = await _assetService.GetAssetDto(id, "duplicate");
            return Ok(ServiceResponse<AssetDto>.Ok(assetDto, "Lấy dữ liệu thành công"));
        }

        /// <summary>
        /// API export danh sách tài sản ra file Excel
        /// </summary>
        /// <param name="q">Từ khóa tìm kiếm</param>
        /// <param name="departmentCode">Mã bộ phận cần lọc</param>
        /// <param name="assetTypeCode">Mã loại tài sản cần lọc</param>
        /// <returns>File Excel</returns>
        /// CreatedBy: tanph (22/11/2025)
        [HttpGet("export")]
        public IActionResult ExportToExcel([FromQuery] string? q, [FromQuery] string? departmentCode, [FromQuery] string? assetTypeCode)
        {
            var excelData = _assetService.ExportToExcel(q, departmentCode, assetTypeCode);
            var fileName = $"DanhSachTaiSan_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(excelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }
}
