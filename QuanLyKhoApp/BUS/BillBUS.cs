using System.Data;
using QuanLyKhoApp.DAL;

namespace QuanLyKhoApp.BUS
{
    public class BillBUS
    {
        private static BillBUS instance;
        public static BillBUS Instance
        {
            get { if (instance == null) instance = new BillBUS(); return instance; }
            private set { instance = value; }
        }

        private BillBUS() { }

        // NGHIỆP VỤ NHẬP KHO TỔNG HỢP
        public bool ImportProduct(int employeeId, int productId, int quantity, decimal price)
        {
            // BƯỚC 1: Tạo tờ hóa đơn nhập
            int billId = BillDAL.Instance.InsertBill(employeeId, "Nhập");

            if (billId > 0)
            {
                // BƯỚC 2: Lưu vào bảng Chi tiết hóa đơn
                bool isDetailInserted = BillDAL.Instance.InsertBillDetail(billId, productId, quantity, price);

                if (isDetailInserted)
                {
                    // BƯỚC 3: Cập nhật số lượng tăng lên trong bảng Sản phẩm (Product)
                    // Lưu ý: Bạn cần đảm bảo đã có hàm UpdateStock trong ProductDAL
                    return ProductDAL.Instance.UpdateStock(productId, quantity);
                }
            }
            return false;
        }

        // Lấy danh sách lịch sử để hiển thị lên GridView
        public DataTable GetBillHistory()
        {
            return BillDAL.Instance.GetBillList();
        }
        // NGHIỆP VỤ XUẤT KHO
        public bool ExportProduct(int employeeId, int productId, int quantity, decimal price)
        {
            // 1. Kiểm tra hàng trong kho có đủ để xuất không
            // Bạn cần lấy thông tin sản phẩm hiện tại (có thể viết thêm hàm GetProductById trong ProductDAL)
            var productList = ProductDAL.Instance.GetListProduct();
            var product = productList.Find(p => p.Id == productId);

            if (product == null || product.Quantity < quantity)
            {
                // Nếu không tìm thấy hoặc số lượng tồn ít hơn số lượng muốn xuất
                return false;
            }

            // 2. Nếu đủ hàng, tiến hành tạo hóa đơn Xuất
            int billId = BillDAL.Instance.InsertBill(employeeId, "Xuất");
            if (billId > 0)
            {
                // 3. Lưu chi tiết hóa đơn
                BillDAL.Instance.InsertBillDetail(billId, productId, quantity, price);

                // 4. CẬP NHẬT KHO (Truyền số âm để trừ số lượng)
                return ProductDAL.Instance.UpdateStock(productId, -quantity);
            }
            return false;
        }
    }
}