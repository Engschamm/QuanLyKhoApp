using System.Collections.Generic;
using QuanLyKhoApp.DAL;
using QuanLyKhoApp.DTO;

namespace QuanLyKhoApp.BUS
{
    public class EmployeeBUS
    {
        private static EmployeeBUS instance;
        public static EmployeeBUS Instance { get { if (instance == null) instance = new EmployeeBUS(); return instance; } }
        private EmployeeBUS() { }

        public List<EmployeeDTO> GetListEmployee() => EmployeeDAL.Instance.GetListEmployee();

        public bool InsertEmployee(string name, string phone, string pos)
           => EmployeeDAL.Instance.InsertEmployee(name, phone, pos);

        public bool UpdateEmployee(int id, string name, string phone, string pos)
            => EmployeeDAL.Instance.UpdateEmployee(id, name, phone, pos);

        public bool DeleteEmployee(int id) => EmployeeDAL.Instance.DeleteEmployee(id);
        public bool Login(string userName, string passWord)
        {
            return EmployeeDAL.Instance.Login(userName, passWord);
        }
    }
}