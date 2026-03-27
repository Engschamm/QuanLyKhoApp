using System.Collections.Generic;
using QuanLyKhoApp.DAL;
using QuanLyKhoApp.DTO;

namespace QuanLyKhoApp.BUS
{
    public class CategoryBUS
    {
        private static CategoryBUS instance;

        public static CategoryBUS Instance
        {
            get { if (instance == null) instance = new CategoryBUS(); return CategoryBUS.instance; }
            private set { CategoryBUS.instance = value; }
        }

        private CategoryBUS() { }

        // Gọi hàm lấy danh sách
        public List<CategoryDTO> GetListCategory()
        {
            return CategoryDAL.Instance.GetListCategory();
        }

        // Gọi hàm thêm
        public bool InsertCategory(string name)
        {
            return CategoryDAL.Instance.InsertCategory(name);
        }

        // Gọi hàm sửa
        public bool UpdateCategory(int id, string name)
        {
            return CategoryDAL.Instance.UpdateCategory(id, name);
        }

        // Gọi hàm xóa
        public bool DeleteCategory(int id)
        {
            return CategoryDAL.Instance.DeleteCategory(id);
        }
    }
}