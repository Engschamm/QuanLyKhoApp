using System;
using System.Collections.Generic;
using System.Data;
using QuanLyKhoApp.DTO;

namespace QuanLyKhoApp.DAL
{
    public class ProductDAL
    {
        private static ProductDAL instance;
        public static ProductDAL Instance
        {
            get { if (instance == null) instance = new ProductDAL(); return instance; }
            private set { instance = value; }
        }

        private ProductDAL() { }

        // --- NHÓM NGHIỆP VỤ CRUD ---

        public List<ProductDTO> GetListProduct()
        {
            List<ProductDTO> list = new List<ProductDTO>();
            string query = @"SELECT p.*, c.Name AS CategoryName, s.Name AS SupplierName 
                             FROM Product p
                             INNER JOIN Category c ON p.CategoryId = c.Id
                             INNER JOIN Supplier s ON p.SupplierId = s.Id";

            DataTable data = DataProvider.Instance.ExecuteQuery(query);
            foreach (DataRow item in data.Rows)
            {
                list.Add(new ProductDTO(item));
            }
            return list;
        }

        public bool InsertProduct(string name, int categoryId, int supplierId, int quantity, decimal price, string unit)
        {
            string query = "INSERT INTO Product (Name, CategoryId, SupplierId, Quantity, Price, Unit) " +
                           "VALUES ( @name , @categoryId , @supplierId , @quantity , @price , @unit )";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { name, categoryId, supplierId, quantity, price, unit }) > 0;
        }

        public bool UpdateProduct(int id, string name, int categoryId, int supplierId, int quantity, decimal price, string unit)
        {
            string query = "UPDATE Product SET Name = @name , CategoryId = @categoryId , SupplierId = @supplierId , " +
                           "Quantity = @quantity , Price = @price , Unit = @unit WHERE Id = @id";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { name, categoryId, supplierId, quantity, price, unit, id }) > 0;
        }

        public bool DeleteProduct(int id)
        {
            return DataProvider.Instance.ExecuteNonQuery("DELETE FROM Product WHERE Id = @id", new object[] { id }) > 0;
        }

        public List<ProductDTO> SearchProductByName(string name)
        {
            List<ProductDTO> list = new List<ProductDTO>();
            string query = @"SELECT p.*, c.Name AS CategoryName, s.Name AS SupplierName 
                             FROM Product p
                             INNER JOIN Category c ON p.CategoryId = c.Id
                             INNER JOIN Supplier s ON p.SupplierId = s.Id
                             WHERE p.Name LIKE @name ";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new object[] { "%" + name + "%" });
            foreach (DataRow item in data.Rows) { list.Add(new ProductDTO(item)); }
            return list;
        }

        // --- NHÓM NGHIỆP VỤ KHO ---

        public bool UpdateStock(int productId, int addedQuantity)
        {
            string query = "UPDATE Product SET Quantity = Quantity + @qty WHERE Id = @id";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { addedQuantity, productId }) > 0;
        }

        // --- NHÓM THỐNG KÊ (DÀNH CHO DASHBOARD) ---

        public int GetTotalProducts()
        {
            return (int)DataProvider.Instance.ExecuteScalar("SELECT COUNT(*) FROM Product");
        }

        public decimal GetTotalInventoryValue()
        {
            string query = "SELECT SUM(CAST(Quantity AS DECIMAL) * Price) FROM Product";
            object result = DataProvider.Instance.ExecuteScalar(query);
            return (result != DBNull.Value) ? Convert.ToDecimal(result) : 0;
        }

        public DataTable GetTopStockChart()
        {
            // Lấy 5 sản phẩm tồn nhiều nhất để vẽ biểu đồ
            string query = "SELECT TOP 5 Name, Quantity FROM Product ORDER BY Quantity DESC";
            return DataProvider.Instance.ExecuteQuery(query);
        }
        // Lấy dữ liệu tỷ lệ hàng hóa theo Loại (Dùng cho biểu đồ Tròn)
        public DataTable GetCategoryRatio()
        {
            // Cực kỳ chú ý chữ "AS TotalQuantity" ở dòng SELECT nhé
            string query = @"SELECT c.Name, SUM(p.Quantity) AS TotalQuantity
                     FROM Product p
                     INNER JOIN Category c ON p.CategoryId = c.Id
                     GROUP BY c.Name";

            return DataProvider.Instance.ExecuteQuery(query);
        }
    }
}