using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Misa.Core.Dtos.Response;
using Misa.Core.Interfaces.Services;

namespace QuanLyTaiSan_Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController<T> : ControllerBase
    {
        protected readonly IBaseService<T> _baseService;
        public BaseController(IBaseService<T> baseService)
        {
            _baseService = baseService;
        }

        /// <summary>
        /// Lấy tất cả bản ghi của bảng trong database
        /// </summary>
        /// <returns>Danh sách tất cả bản ghi</returns>
        /// CreatedBy: tanph (16/11/2025)
        
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var entities = await _baseService.GetAllAsync();
            return Ok(ServiceResponse<IEnumerable<T>>.Ok(entities, "Lấy dữ liệu thành công"));
        }

        /// <summary>
        /// Lấy bản ghi theo Id và mode
        /// </summary>
        /// <param name="id">Id bản ghi cần lấy</param>
        /// <param name="mode"></param>
        /// <returns></returns>
        /// CreatedBy: tanph (16/11/2025)

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, [FromQuery] string? mode)
        {
            var entity = await _baseService.GetByIdAsync(id);
            return Ok(ServiceResponse<T>.Ok(entity, "Lấy dữ liệu thành công"));
        }

        /// <summary>
        /// API tự động generate mã mới
        /// </summary>
        /// <returns>Mã mới (VD: TS0001, TS0002...)</returns>
        /// CreatedBy: tanph (20/11/2025)
        [HttpGet("new-code")]
        public async Task<IActionResult> GetNewCode()
        {
            var newCode = await _baseService.GenerateNewCodeAsync();
            return Ok(ServiceResponse<string>.Ok(newCode, "Lấy mã mới thành công"));
        }

        /// <summary>
        /// Xử lý thêm mới bản ghi
        /// </summary>
        /// <param name="entity">Dữ liệu cần thêm</param>
        /// <returns>Số bản ghi bị ảnh hưởng trong database (1 - Thành công, 0 - Thất bại)</returns>
        /// CreatedBy: tanph (16/11/2025)
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] T entity)
        {
            var result = await _baseService.InsertAsync(entity);
            if (result > 0)
            {
                return StatusCode(201, ServiceResponse<int>.Ok(result, "Thêm mới dữ liệu thành công"));
            }
            else
            {
                return StatusCode(400, ServiceResponse<int>.Error("Thêm mới dữ liệu thất bại"));
            }
        }

        /// <summary>
        /// Xử lý cập nhật bản ghi
        /// </summary>
        /// <param name="entity">Dữ liệu thay đổi</param>
        /// <param name="id">Id của bản ghi cần thay đổi</param>
        /// <returns>Số bản ghi bị ảnh hưởng trong database (1 - Thành công, 0 - Thất bại)</returns>
        /// CreatedBy: tanph (16/11/2025)
        [HttpPut("{id}")]        
        public async Task<IActionResult> Put([FromBody] T entity, Guid id)
        {
            var result = await _baseService.UpdateAsync(entity, id);
            if (result > 0)
            {
                return Ok(ServiceResponse<int>.Ok(result, "Cập nhật dữ liệu thành công"));
            }
            else
            {
                return StatusCode(400, ServiceResponse<int>.Error("Cập nhật dữ liệu thất bại"));
            }
        }

        /// <summary>
        /// Xử lý xóa bản ghi
        /// </summary>
        /// <param name="id">Id của bản ghi cần xóa</param>
        /// <returns>Số bản ghi bị ảnh hưởng trong database (1 - Thành công, 0 - Thất bại)</returns>
        /// CreatedBy: tanph (16/11/2025)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _baseService.DeleteAsync(id);
            if (result > 0)
            {
                return Ok(ServiceResponse<int>.Ok(result, "Xóa dữ liệu thành công"));
            }
            else
            {
                return StatusCode(400, ServiceResponse<int>.Error("Xóa dữ liệu thất bại"));
            }
        }
    }
}
