using System;
using System.Collections.Generic;
using QuanLyKhoApp.DAL;
using QuanLyKhoApp.DTO;

namespace QuanLyKhoApp.BUS
{
    public class ProductBUS
    {
        // 1. Áp dụng Singleton Pattern
        private static ProductBUS instance;

        public static ProductBUS Instance
        {
            get { if (instance == null) instance = new ProductBUS(); return ProductBUS.instance; }
            private set { ProductBUS.instance = value; }
        }

        private ProductBUS() { }

        // 2. Lấy danh sách sản phẩm (Chỉ cần gọi thẳng xuống DAL)
        public List<ProductDTO> GetListProduct()
        {
            return ProductDAL.Instance.GetListProduct();
        }

        // 3. Thêm sản phẩm (Có kiểm tra nghiệp vụ / Logic)
        public bool InsertProduct(string name, int categoryId, int supplierId, int quantity, decimal price, string unit)
        {
            // Kiểm tra dữ liệu đầu vào (Validation)
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Tên sản phẩm không được để trống!");
            }
            if (quantity < 0)
            {
                throw new Exception("Số lượng tồn kho không được nhỏ hơn 0!");
            }
            if (price < 0)
            {
                throw new Exception("Đơn giá không hợp lệ!");
            }

            // Nếu vượt qua hết các bài kiểm tra, mới đẩy xuống DAL để lưu vào Database
            return ProductDAL.Instance.InsertProduct(name, categoryId, supplierId, quantity, price, unit);
        }

        // 4. Sửa sản phẩm
        public bool UpdateProduct(int id, string name, int categoryId, int supplierId, int quantity, decimal price, string unit)
        {
            // Tương tự, kiểm tra dữ liệu trước khi cho phép sửa
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new Exception("Tên sản phẩm không được để trống!");
            }
            if (quantity < 0 || price < 0)
            {
                throw new Exception("Số lượng và đơn giá không được âm!");
            }

            return ProductDAL.Instance.UpdateProduct(id, name, categoryId, supplierId, quantity, price, unit);
        }

        // 5. Xóa sản phẩm
        public bool DeleteProduct(int id)
        {
            // Có thể thêm logic kiểm tra: Ví dụ sản phẩm đã có trong hóa đơn thì không cho xóa, chỉ cho ẩn đi.
            // Tạm thời ở mức cơ bản, ta cho phép xóa thẳng.
            return ProductDAL.Instance.DeleteProduct(id);
        }
        public List<ProductDTO> SearchProductByName(string name)
        {
            return ProductDAL.Instance.SearchProductByName(name);
        }
    }
}