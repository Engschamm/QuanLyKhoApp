using System;
using System.Collections.Generic;
using System.Data;
using QuanLyKhoApp.DTO;

namespace QuanLyKhoApp.DAL
{
    public class CategoryDAL
    {
        private static CategoryDAL instance;

        public static CategoryDAL Instance
        {
            get { if (instance == null) instance = new CategoryDAL(); return CategoryDAL.instance; }
            private set { CategoryDAL.instance = value; }
        }

        private CategoryDAL() { }

        // 1. Lấy danh sách loại sản phẩm
        public List<CategoryDTO> GetListCategory()
        {
            List<CategoryDTO> list = new List<CategoryDTO>();
            string query = "SELECT * FROM Category";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow item in data.Rows)
            {
                CategoryDTO category = new CategoryDTO(item);
                list.Add(category);
            }
            return list;
        }

        // 2. Thêm loại sản phẩm mới
        public bool InsertCategory(string name)
        {
            string query = "INSERT INTO Category (Name) VALUES ( @name )";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { name });
            return result > 0;
        }

        // 3. Sửa loại sản phẩm
        public bool UpdateCategory(int id, string name)
        {
            string query = "UPDATE Category SET Name = @name WHERE Id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { name, id });
            return result > 0;
        }

        // 4. Xóa loại sản phẩm
        public bool DeleteCategory(int id)
        {
            string query = "DELETE FROM Category WHERE Id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { id });
            return result > 0;
        }
    }
}