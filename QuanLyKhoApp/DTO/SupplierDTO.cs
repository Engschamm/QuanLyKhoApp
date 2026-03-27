using System;
using System.Data;

namespace QuanLyKhoApp.DTO
{
    public class SupplierDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // THÊM 2 DÒNG NÀY VÀO:
        public string Phone { get; set; }
        public string Address { get; set; }

        public SupplierDTO(DataRow row)
        {
            this.Id = (int)row["Id"];
            this.Name = row["Name"].ToString();

            // VÀ THÊM 2 DÒNG NÀY ĐỂ HÚT DỮ LIỆU TỪ SQL:
            this.Phone = row["Phone"].ToString();
            this.Address = row["Address"].ToString();
        }
    }
}