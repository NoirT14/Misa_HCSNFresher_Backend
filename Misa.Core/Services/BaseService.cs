using Misa.Core.Exceptions;
using Misa.Core.Interfaces.Repositories;
using Misa.Core.Interfaces.Services;
using Misa.Core.MISAAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Services
{
    public class BaseService<T> : IBaseService<T> where T : class
    {
        protected readonly IBaseRepository<T> _baseRepository;
        public BaseService(IBaseRepository<T> baseRepository)
        {
            _baseRepository = baseRepository;
        }

        /// <summary>
        /// Xử lý xóa bản ghi
        /// </summary>
        /// <param name="id">Id của bản ghi cần xóa</param>
        /// <returns>Số bản ghi bị ảnh hưởng trong database (1 - Thành công, 0 - Thất bại)</returns>
        /// CreatedBy: tanph (16/11/2025)
        public async Task<int> DeleteAsync(Guid id)
        {
            await _baseRepository.GetByIdAsync(id);
            return await _baseRepository.DeleteAsync(id);
        }

        /// <summary>
        /// Tự động generate mã mới dựa trên prefix của entity
        /// </summary>
        /// <returns>Mã mới (VD: TS0001, TS0002...)</returns>
        /// CreatedBy: tanph (20/11/2025)
        public async Task<string> GenerateNewCodeAsync()
        {
            return await _baseRepository.GenerateNewCode();
        }

        /// <summary>
        /// Lấy tất cả bản ghi của entity T
        /// </summary>
        /// <returns>Danh sách tất cả các bản ghi</returns>
        /// CreatedBy: tanph (16/11/2025)
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _baseRepository.GetAllAsync();
        }

        /// <summary>
        /// Lấy bản ghi theo Id
        /// </summary>
        /// <param name="id">Id bản ghi cần lấy</param>
        /// <returns>Bản ghi</returns>
        /// <exception cref="NotFoundException">Nếu không tìm thấy bản ghi</exception>
        /// CreatedBy: tanph (16/11/2025)
        public async Task<T> GetByIdAsync(Guid id)
        {
            var entity = await _baseRepository.GetByIdAsync(id);
            if(entity == null)
            {
                throw new NotFoundException("Không tìm thấy dữ liệu");
            }
            return entity;
        }

        /// <summary>
        /// Xử lý thêm mới bản ghi
        /// </summary>
        /// <param name="entity">Dữ liệu cần thêm</param>
        /// <returns>Số bản ghi bị ảnh hưởng trong database (1 - Thành công, 0 - Thất bại)</returns>
        /// CreatedBy: tanph (16/11/2025)
        /// ModifiedBy: tanph (20/11/2025) - Thêm validate NotEmpty và MaxLength
        public async Task<int> InsertAsync(T entity)
        {
            // Validate trước khi insert
            ValidateNotEmpty(entity);
            ValidateMaxLength(entity);

            return await _baseRepository.InsertAsync(entity);
        }

        /// <summary>
        /// Xử lý cập nhật bản ghi
        /// </summary>
        /// <param name="entity">Dữ liệu thay đổi</param>
        /// <param name="id">Id của bản ghi cần thay đổi</param>
        /// <returns>Số bản ghi bị ảnh hưởng trong database (1 - Thành công, 0 - Thất bại)</returns>
        /// <exception cref="NotFoundException">Nếu không tìm thấy bản ghi cần cập nhật</exception>
        /// CreatedBy: tanph (16/11/2025)
        /// ModifiedBy: tanph (20/11/2025) - Thêm validate NotEmpty và MaxLength
        public async Task<int> UpdateAsync(T entity, Guid id)
        {
            // Validate trước khi update
            ValidateNotEmpty(entity);
            ValidateMaxLength(entity);

            await _baseRepository.GetByIdAsync(id);
            var result = await _baseRepository.UpdateAsync(entity, id);
            if(result == 0)
            {
                throw new NotFoundException("Cập nhật thất bại, không tìm thấy dữ liệu");
            }
            else
            {
                return result;
            }
        }

        /// <summary>
        /// Validate NotEmpty cho các property có NotEmptyAttribute
        /// </summary>
        /// <param name="entity">Entity cần validate</param>
        /// <exception cref="ValidateException">Nếu field rỗng hoặc null</exception>
        /// CreatedBy: tanph (20/11/2025)
        protected void ValidateNotEmpty(T entity)
        {
            var props = entity.GetType().GetProperties()
                .Where(p => Attribute.IsDefined(p, typeof(NotEmptyAttribute)));

            var errors = new List<string>();

            foreach (var prop in props)
            {
                var attr = prop.GetCustomAttribute<NotEmptyAttribute>();
                var value = prop.GetValue(entity);

                // Check null
                if (value == null)
                {
                    errors.Add($"{attr.Name} không được để trống");
                    continue;
                }

                // Check empty string
                if (prop.PropertyType == typeof(string))
                {
                    var stringValue = value as string;
                    if (string.IsNullOrWhiteSpace(stringValue))
                    {
                        errors.Add($"{attr.Name} không được để trống");
                    }
                }

                // Check default values cho các kiểu primitive
                if (prop.PropertyType == typeof(int) && (int)value == 0)
                {
                    errors.Add($"{attr.Name} không được để trống");
                }

                if (prop.PropertyType == typeof(decimal) && (decimal)value == 0)
                {
                    errors.Add($"{attr.Name} không được để trống");
                }

                if (prop.PropertyType == typeof(Guid) && (Guid)value == Guid.Empty)
                {
                    errors.Add($"{attr.Name} không được để trống");
                }

                if (prop.PropertyType == typeof(DateTime) && (DateTime)value == default(DateTime))
                {
                    errors.Add($"{attr.Name} không được để trống");
                }
            }

            if (errors.Any())
            {
                throw new ValidateException(string.Join(", ", errors));
            }
        }

        /// <summary>
        /// Validate MaxLength cho các property có MaxLengthAttribute
        /// </summary>
        /// <param name="entity">Entity cần validate</param>
        /// <exception cref="ValidateException">Nếu vượt quá độ dài cho phép</exception>
        /// CreatedBy: tanph (20/11/2025)
        protected void ValidateMaxLength(T entity)
        {
            var props = entity.GetType().GetProperties()
                .Where(p => Attribute.IsDefined(p, typeof(MaxLengthAttribute)));

            var errors = new List<string>();

            foreach (var prop in props)
            {
                var attr = prop.GetCustomAttribute<MaxLengthAttribute>();
                var value = prop.GetValue(entity) as string;

                if (!string.IsNullOrEmpty(value) && value.Length > attr.Length)
                {
                    errors.Add($"{attr.Name} không được vượt quá {attr.Length} ký tự");
                }
            }

            if (errors.Any())
            {
                throw new ValidateException(string.Join(", ", errors));
            }
        }
    }
}
