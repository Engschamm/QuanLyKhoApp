using System;
using System.Collections.Generic;
using System.Data;
using QuanLyKhoApp.DTO;

namespace QuanLyKhoApp.DAL
{
    public class EmployeeDAL
    {
        private static EmployeeDAL instance;
        public static EmployeeDAL Instance
        {
            get { if (instance == null) instance = new EmployeeDAL(); return instance; }
            private set { instance = value; }
        }

        private EmployeeDAL() { }

        // --- NHÓM NGHIỆP VỤ HỆ THỐNG ---

        public bool Login(string userName, string passWord)
        {
            string query = "SELECT COUNT(*) FROM Employee WHERE Name = @user AND Password = @pass";
            int result = (int)DataProvider.Instance.ExecuteScalar(query, new object[] { userName, passWord });
            return result > 0;
        }

        public int GetTotalEmployees()
        {
            return (int)DataProvider.Instance.ExecuteScalar("SELECT COUNT(*) FROM Employee");
        }

        // --- NHÓM NGHIỆP VỤ CRUD ---

        public List<EmployeeDTO> GetListEmployee()
        {
            List<EmployeeDTO> list = new List<EmployeeDTO>();
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT * FROM Employee");
            foreach (DataRow item in data.Rows)
            {
                list.Add(new EmployeeDTO(item));
            }
            return list;
        }

        public bool InsertEmployee(string name, string phone, string pos)
        {
            // Mặc định Password = 1, Role = Nhân viên khi mới thêm
            string query = "INSERT INTO Employee (Name, Password, DisplayName, Role, Phone, Position) " +
                           "VALUES ( @name , '1' , @display , N'Nhân viên' , @phone , @pos )";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { name, name, phone, pos }) > 0;
        }

        public bool UpdateEmployee(int id, string name, string phone, string pos)
        {
            string query = "UPDATE Employee SET Name = @name , DisplayName = @display , Phone = @phone , Position = @pos WHERE Id = @id";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { name, name, phone, pos, id }) > 0;
        }

        public bool DeleteEmployee(int id)
        {
            return DataProvider.Instance.ExecuteNonQuery("DELETE FROM Employee WHERE Id = @id", new object[] { id }) > 0;
        }

        // Thêm hàm đổi mật khẩu nếu bạn muốn phát triển thêm sau này
        public bool ChangePassword(string userName, string newPass)
        {
            string query = "UPDATE Employee SET Password = @pass WHERE Name = @user";
            return DataProvider.Instance.ExecuteNonQuery(query, new object[] { newPass, userName }) > 0;
        }
    }
}