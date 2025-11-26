using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Interfaces.Repositories
{
    public interface IBaseRepository<T> where T : class
    {
        // <summary>
        /// Lấy tất cả bản ghi
        /// </summary>
        /// <returns>Danh sách tất cả bản ghi</returns>
        /// CreatedBy: tanph (16/11/2025)
        Task<IEnumerable<T>> GetAllAsync();

        // <summary>
        /// Lấy bản ghi theo Id
        /// </summary>
        /// <param name="id">Id bản ghi cần lấy</param>
        /// <returns>Bản ghi</returns>
        /// CreatedBy: tanph (16/11/2025)
        Task<T> GetByIdAsync(Guid id);

        /// <summary>
        /// Xử lý thêm mới bản ghi
        /// </summary>
        /// <param name="entity">Dữ liệu cần thêm</param>
        /// <returns>Số bản ghi bị ảnh hưởng trong database (1 - Thành công, 0 - Thất bại)</returns>
        /// CreatedBy: tanph (16/11/2025)
        Task<int> InsertAsync(T entity);

        /// <summary>
        /// Xử lý cập nhật bản ghi
        /// </summary>
        /// <param name="entity">Dữ liệu thay đổi</param>
        /// <param name="id">Id của bản ghi cần thay đổi</param>
        /// <returns>Số bản ghi bị ảnh hưởng trong database (1 - Thành công, 0 - Thất bại)</returns>
        /// CreatedBy: tanph (16/11/2025)
        Task<int> UpdateAsync(T entity, Guid id);

        /// <summary>
        /// Xử lý xóa bản ghi
        /// </summary>
        /// <param name="id">Id của bản ghi cần xóa</param>
        /// <returns>Số bản ghi bị ảnh hưởng trong database (1 - Thành công, 0 - Thất bại)</returns>
        /// CreatedBy: tanph (16/11/2025)
        Task<int> DeleteAsync(Guid id);


        /// <summary>
        /// Kiểm tra các trường unique đã tồn tại trong hệ thống chưa.
        /// Throw ValidateException nếu đã tồn tại.
        /// </summary>
        /// <param name="entity">Dữ liệu cần kiểm tra</param>
        /// <param name="id">Id của bản ghi hiện tại (dùng khi UPDATE, null khi INSERT)</param>
        /// <exception cref="ValidateException">Khi có trường unique bị trùng</exception>
        /// CreatedBy: tanph (16/11/2025)
        Task CheckCodeExistAsync(T entity, Guid? id = null);

        /// <summary>
        /// Hàm sinh mã mới theo tiền tố
        /// Công thức: Lấy cái mới nhất ra sau đó + 1 
        /// </summary>
        /// <returns>Mã tài sản mới</returns>
        /// CreatedBy: tanph (16/11/2025)
        Task<string> GenerateNewCode();
    }
}
