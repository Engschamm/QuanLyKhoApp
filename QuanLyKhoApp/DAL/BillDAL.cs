using System;
using System.Collections.Generic;
using System.Data;
using QuanLyKhoApp.DTO;

namespace QuanLyKhoApp.DAL
{
    public class BillDAL
    {
        private static BillDAL instance;
        public static BillDAL Instance
        {
            get { if (instance == null) instance = new BillDAL(); return instance; }
            private set { instance = value; }
        }

        private BillDAL() { }

        // 1. Tạo hóa đơn mới và trả về ID vừa tạo (Dùng ExecuteScalar để lấy ID tự tăng)
        public int InsertBill(int employeeId, string type)
        {
            // Cột Type trong SQL của bạn là NVARCHAR(50) lưu 'Nhập' hoặc 'Xuất'
            string query = "INSERT INTO Bill (EmployeeId, Type, Date) OUTPUT INSERTED.Id VALUES ( @empId , @type , GETDATE() )";

            try
            {
                object result = DataProvider.Instance.ExecuteScalar(query, new object[] { employeeId, type });
                return (result != null) ? (int)result : -1;
            }
            catch { return -1; }
        }

        // 2. Chèn chi tiết hóa đơn (Từng món hàng trong hóa đơn đó)
        public bool InsertBillDetail(int billId, int productId, int quantity, decimal price)
        {
            string query = "INSERT INTO BillDetail (BillId, ProductId, Quantity, Price) VALUES ( @bId , @pId , @qty , @price )";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new object[] { billId, productId, quantity, price });
            return result > 0;
        }

        // 3. Lấy danh sách lịch sử hóa đơn để hiển thị lên bảng
        public DataTable GetBillList()
        {
            // Join với bảng Employee để lấy tên người nhập cho dễ nhìn
            string query = @"SELECT b.Id, b.Date, e.DisplayName AS [EmployeeName], b.Type 
                             FROM Bill b 
                             INNER JOIN Employee e ON b.EmployeeId = e.Id 
                             ORDER BY b.Date DESC";
            return DataProvider.Instance.ExecuteQuery(query);
        }
        public DataTable GetStatistic(DateTime fromDate, DateTime toDate)
        {
            // Câu lệnh lấy: Mã đơn, Ngày, Tên NV, Tên SP, Loại, Số lượng, Đơn giá, Thành tiền
            string query = @"SELECT b.Id, b.Date, e.DisplayName as EmployeeName, p.Name as ProductName, 
                            b.Type, bd.Quantity, bd.Price, (bd.Quantity * bd.Price) as Total
                     FROM Bill b
                     JOIN BillDetail bd ON b.Id = bd.BillId
                     JOIN Employee e ON b.EmployeeId = e.Id
                     JOIN Product p ON bd.ProductId = p.Id
                     WHERE b.Date BETWEEN @from AND @to";

            return DataProvider.Instance.ExecuteQuery(query, new object[] { fromDate, toDate });
        }
    }
}