using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKhoApp.DTO
{
    public class ProductDTO
    {
        // 1. Các thuộc tính cơ bản
        public int Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public int SupplierId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Unit { get; set; }

        // --- MỚI THÊM: 2 thuộc tính để chứa Tên (Chữ hiển thị lên bảng) ---
        public string CategoryName { get; set; }
        public string SupplierName { get; set; }

        // 2. Constructor không tham số
        public ProductDTO() { }

        // 3. Constructor đầy đủ tham số
        public ProductDTO(int id, string name, int categoryId, int supplierId, int quantity, decimal price, string unit)
        {
            this.Id = id;
            this.Name = name;
            this.CategoryId = categoryId;
            this.SupplierId = supplierId;
            this.Quantity = quantity;
            this.Price = price;
            this.Unit = unit;
        }

        // 4. Constructor lấy từ DataRow
        public ProductDTO(DataRow row)
        {
            this.Id = (int)row["Id"];
            this.Name = row["Name"].ToString();
            this.CategoryId = (int)row["CategoryId"];
            this.SupplierId = (int)row["SupplierId"];
            this.Quantity = (int)row["Quantity"];
            this.Price = Convert.ToDecimal(row["Price"]);
            this.Unit = row["Unit"].ToString();

            // --- MỚI THÊM: Hút cột Tên từ câu lệnh JOIN SQL vào biến ---
            // Dùng if để tránh lỗi nếu các bảng khác gọi DTO mà không có cột Name
            if (row.Table.Columns.Contains("CategoryName"))
            {
                this.CategoryName = row["CategoryName"].ToString();
            }
            if (row.Table.Columns.Contains("SupplierName"))
            {
                this.SupplierName = row["SupplierName"].ToString();
            }
        }
    }
}