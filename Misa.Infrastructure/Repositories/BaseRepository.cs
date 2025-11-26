using Dapper;
using Microsoft.Extensions.Configuration;
using Misa.Core.Exceptions;
using Misa.Core.Interfaces.Repositories;
using Misa.Core.MISAAttributes;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Infrastructure.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly string connectionString;
        protected MySqlConnection SqlConnection;
        public BaseRepository(IConfiguration configuration)
        {
            /// <summary>
            /// Kết nối Repo với database qua connection string
            /// </summary>
            /// CreatedBy: tanph (16/11/2025)
            connectionString = configuration.GetConnectionString("MisaConnection");
        }

        /// <summary>
        /// Kiểm tra các trường unique đã tồn tại trong hệ thống chưa.
        /// Kiểm tra prefix nếu có [PrefixAttribute].
        /// Throw ValidateException nếu đã tồn tại hoặc sai prefix.
        /// </summary>
        /// <param name="entity">Dữ liệu cần kiểm tra</param>
        /// <param name="id">Id của bản ghi hiện tại (dùng khi UPDATE, null khi INSERT)</param>
        /// <exception cref="ValidateException">Khi có trường unique bị trùng hoặc sai prefix</exception>
        /// CreatedBy: tanph (16/11/2025)
        public async Task CheckCodeExistAsync(T entity, Guid? id = null)
        {
            var tableName = GetTableName();

            //Lấy các props có thuộc tính [Unique]
            var props = entity.GetType().GetProperties()
                .Where(prop => Attribute.IsDefined(prop, typeof(UniqueAttribute))).ToList();

            if (!props.Any())
            {
                return;
            }

            var setClauses = new List<string>();
            var fieldNames = new List<string>();
            DynamicParameters parameters = new DynamicParameters();
            // Lặp qua các props để lấy giá trị và ColumnNameAttribute
            foreach (var prop in props)
            {
                var columnAttr = prop.GetCustomAttribute<ColumnNameAttribute>();
                var uniqueAttr = prop.GetCustomAttribute<UniqueAttribute>();
                var prefixAttr = prop.GetCustomAttribute<PrefixAttribute>();
                string columnName = columnAttr != null ? columnAttr.ColumnName : prop.Name;
                var propValue = prop.GetValue(entity);

                // Kiểm tra prefix nếu property có [PrefixAttribute]
                if (prefixAttr != null && propValue != null)
                {
                    string codeValue = propValue.ToString();
                    string expectedPrefix = prefixAttr.Name;

                    if (!codeValue.StartsWith(expectedPrefix))
                    {
                        throw new ValidateException($"{uniqueAttr.Name} phải bắt đầu bằng \"{expectedPrefix}\"");
                    }
                }

                setClauses.Add($"{columnName} = @{columnName}");
                parameters.Add("@" + columnName, propValue);
                fieldNames.Add(uniqueAttr.Name);
            }

            var sql = $"SELECT COUNT(1) FROM {tableName} WHERE {string.Join(" OR ", setClauses)}";

            // Nếu là cập nhật thì loại trừ bản ghi hiện tại bằng cách thêm điều kiện AND PrimaryKey != id
            var pkProp = entity.GetType().GetProperties()
            .FirstOrDefault(p => Attribute.IsDefined(p, typeof(PrimaryKey)));
            if (id != null && pkProp != null)
            {
                var pkColumn = pkProp.GetCustomAttribute<ColumnNameAttribute>()?.ColumnName ?? pkProp.Name;
                sql += $" AND {pkColumn} <> @id";
                parameters.Add("@id", id);
            }

            using (SqlConnection = new MySqlConnection(connectionString))
            {
                var data = await SqlConnection.ExecuteScalarAsync<int>(sql, parameters);
                if (data > 0)
                {
                    var fieldName = fieldNames.Count == 1
                        ? fieldNames[0]
                        : string.Join(", ", fieldNames);
                    throw new ValidateException($"{fieldName} đã tồn tại trong hệ thống");
                }
            }
        }

        /// <summary>
        /// Xử lý xóa bản ghi
        /// </summary>
        /// <param name="id">Id của bản ghi cần xóa</param>
        /// <returns>Số bản ghi bị ảnh hưởng trong database (1 - Thành công, 0 - Thất bại)</returns>
        /// CreatedBy: tanph (16/11/2025)
        public async Task<int> DeleteAsync(Guid id)
        {
            var tableName = GetTableName();
            var columnName = GetPrimaryKeyColumn();
            string sql = $"DELETE FROM {tableName} WHERE {columnName} = @Id";
            using (SqlConnection = new MySqlConnection(connectionString))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@Id", id);
                var data = await SqlConnection.ExecuteAsync(sql, parameters);
                return data;
            }
        }

        /// <summary>
        /// Lấy tất cả bản ghi của bảng trong database
        /// </summary>
        /// <returns>Danh sách tất cả bản ghi</returns>
        /// CreatedBy: tanph (16/11/2025)
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var tableName = GetTableName();
            string sql = $"SELECT * FROM {tableName}";
            using (SqlConnection = new MySqlConnection(connectionString))
            {
                var data = await SqlConnection.QueryAsync<T>(sql);
                return data;
            }
        }

        /// <summary>
        /// Lấy bản ghi theo Id
        /// </summary>
        /// <param name="id">Id bản ghi cần lấy</param>
        /// <returns>Bản ghi</returns>
        /// CreatedBy: tanph (16/11/2025)
        public async Task<T> GetByIdAsync(Guid id)
        {
            var tableName = GetTableName();
            var columnName = GetPrimaryKeyColumn();

            string sql = $"SELECT * FROM {tableName} WHERE {columnName} = @Id";
            using (SqlConnection = new MySqlConnection(connectionString))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@Id", id);
                var data = await SqlConnection.QueryFirstOrDefaultAsync<T>(sql, parameters);
                return data;
            }
        }

        /// <summary>
        /// Xử lý thêm mới bản ghi
        /// </summary>
        /// <param name="entity">Dữ liệu cần thêm</param>
        /// <returns>Số bản ghi bị ảnh hưởng trong database (1 - Thành công, 0 - Thất bại)</returns>
        /// CreatedBy: tanph (16/11/2025)
        public virtual async Task<int> InsertAsync(T entity)
        {
            await CheckCodeExistAsync(entity);
            var tableName = GetTableName();
            var props = entity.GetType().GetProperties();

            // Tạo danh sách tên cột và tham số
            var columns = new List<string>();
            var values = new List<string>();
            DynamicParameters parameters = new DynamicParameters();

            foreach (var prop in props)
            {
                var primaryKeyAttr = prop.GetCustomAttribute<PrimaryKey>();
                bool isPK = primaryKeyAttr != null;

                //Nếu là Guid PK thì tự sinh Guid
                if(isPK)
                {
                    prop.SetValue(entity, Guid.NewGuid());
                }

                //Lây tên cột từ attribute
                var columnAttr = prop.GetCustomAttribute<ColumnNameAttribute>();
                string columnName = columnAttr != null ? columnAttr.ColumnName : prop.Name;

                columns.Add(columnName);
                values.Add("@" + columnName);
                parameters.Add("@" + columnName, prop.GetValue(entity));
            }

            var sql = $"INSERT INTO {tableName} ({string.Join(", ", columns)}) VALUES ({string.Join(", ", values)})";

            using (SqlConnection = new MySqlConnection(connectionString))
            {
                var data = await SqlConnection.ExecuteAsync(sql, parameters);
                return data;
            }
        }

        /// <summary>
        /// Xử lý cập nhật bản ghi
        /// </summary>
        /// <param name="entity">Dữ liệu thay đổi</param>
        /// <param name="id">Id của bản ghi cần thay đổi</param>
        /// <returns>Số bản ghi bị ảnh hưởng trong database (1 - Thành công, 0 - Thất bại)</returns>
        /// CreatedBy: tanph (16/11/2025)
        public virtual async Task<int> UpdateAsync(T entity, Guid id)
        {
            await CheckCodeExistAsync(entity, id);
            var tableName = GetTableName();
            var props = entity.GetType().GetProperties();
            var setClauses = new List<string>();
            DynamicParameters parameters = new DynamicParameters();

            string? primaryKeyColumn = null;
            object? primaryKeyValue = null;

            foreach (var prop in props)
            {
                //Lấy attribute khóa chính
                var primaryKeyAttr = prop.GetCustomAttribute<PrimaryKey>();
                var columnAttr = prop.GetCustomAttribute<ColumnNameAttribute>();
                string columnName = columnAttr != null ? columnAttr.ColumnName : prop.Name;

                var propValue = prop.GetValue(entity);

                if(primaryKeyAttr != null)
                {
                    primaryKeyColumn = columnName;
                    primaryKeyValue = id;
                    continue;
                }
                setClauses.Add($"{columnName} = @{columnName}");
                parameters.Add("@" + columnName, propValue);
            }
            parameters.Add("@" + primaryKeyColumn, primaryKeyValue);

            var sql = $"UPDATE {tableName} SET {string.Join(", ", setClauses)} WHERE {primaryKeyColumn} = @{primaryKeyColumn}";

            using (SqlConnection = new MySqlConnection(connectionString))
            {
                var data = await SqlConnection.ExecuteAsync(sql, parameters);
                return data;
            }
        }

        /// <summary>
        /// Lấy tên bảng trong database từ attribute gán trên class entity
        /// </summary>
        /// <returns>Tên bảng trong DB</returns>
        /// CreatedBy: tanph (16/11/2025)
        public static string GetTableName()
        {
            var type = typeof(T);
            var tableName = type.Name;
            var attr = (TableAttribute?)Attribute.GetCustomAttribute(type, typeof(TableAttribute));
            if (attr != null)
            {
                tableName = attr.TableName;
            }
            return tableName.ToLower();
        }

        /// <summary>
        /// Lấy tên cột khóa chính của entity dựa theo attribute
        /// </summary>
        /// <returns>Tên cột trong database</returns>
        /// CreatedBy: tanph (16/11/2025)
        public static string GetPrimaryKeyColumn()
        {
            var tableName = GetTableName();
            var type = typeof(T);
            var PKProp = type.GetProperties().FirstOrDefault(prop => Attribute.IsDefined(prop, typeof(PrimaryKey)));

            var columnAttr = PKProp.GetCustomAttribute<ColumnNameAttribute>();
            var columnName = columnAttr?.ColumnName ?? PKProp.Name.ToLower();
            return columnName;
        }

        /// <summary>
        /// Tự động generate mã mới dựa trên prefix của entity
        /// </summary>
        /// <returns>Mã mới (VD: TS0001, TS0002...)</returns>
        /// CreatedBy: tanph (16/11/2025)
        public async Task<string> GenerateNewCode()
        {
            var tableName = GetTableName();

            // Lấy property có PrefixAttribute
            var prefixProp = typeof(T).GetProperties()
                .FirstOrDefault(p => Attribute.IsDefined(p, typeof(PrefixAttribute)));

            if (prefixProp == null)
            {
                throw new ValidateException("Entity không có PrefixAttribute để generate code");
            }

            var prefixAttr = prefixProp.GetCustomAttribute<PrefixAttribute>();
            var prefix = prefixAttr.Name; // VD: "TS"

            var columnAttr = prefixProp.GetCustomAttribute<ColumnNameAttribute>();
            var columnName = columnAttr?.ColumnName ?? prefixProp.Name.ToLower();

            // Query MAX(code) WHERE code LIKE 'TS%'
            var sql = $"SELECT {columnName} FROM {tableName} WHERE {columnName} LIKE CONCAT(@prefix, '%') ORDER BY {columnName} DESC LIMIT 1";

            using (SqlConnection = new MySqlConnection(connectionString))
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@prefix", prefix);

                var maxCode = await SqlConnection.QueryFirstOrDefaultAsync<string>(sql, parameters);

                if (string.IsNullOrEmpty(maxCode))
                {
                    // Chưa có mã nào -> Trả về TS0001
                    return $"{prefix}0001";
                }

                // Parse số từ maxCode (TS0001 -> 1)
                var numberPart = maxCode.Substring(prefix.Length);

                if (!int.TryParse(numberPart, out int number))
                {
                    // Nếu parse không được thì bắt đầu từ 1
                    return $"{prefix}0001";
                }

                // Tăng lên 1 và format lại (2 -> 0002)
                var newNumber = number + 1;
                var paddedNumber = newNumber.ToString().PadLeft(numberPart.Length, '0');
                return $"{prefix}{paddedNumber}";
            }
        }
    }
}
