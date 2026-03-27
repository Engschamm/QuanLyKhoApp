using System;
using System.Data;

namespace QuanLyKhoApp.DTO
{
    public class EmployeeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }        // Username
        public string Password { get; set; }
        public string DisplayName { get; set; }
        public string Role { get; set; }
        public string Phone { get; set; }
        public string Position { get; set; }

        public EmployeeDTO() { }

        public EmployeeDTO(DataRow row)
        {
            // Dùng Convert.ToInt32 để tránh lỗi lệch kiểu dữ liệu giữa SQL và C#
            this.Id = Convert.ToInt32(row["Id"]);

            // Kiểm tra DBNull.Value để tránh lỗi khi ô trong database bị trống
            this.Name = row["Name"] != DBNull.Value ? row["Name"].ToString() : "";
            this.Password = row["Password"] != DBNull.Value ? row["Password"].ToString() : "";
            this.DisplayName = row["DisplayName"] != DBNull.Value ? row["DisplayName"].ToString() : "";
            this.Role = row["Role"] != DBNull.Value ? row["Role"].ToString() : "";
            this.Phone = row["Phone"] != DBNull.Value ? row["Phone"].ToString() : "";
            this.Position = row["Position"] != DBNull.Value ? row["Position"].ToString() : "";
        }
    }
}