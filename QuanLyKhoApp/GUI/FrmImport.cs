using System;
using System.Windows.Forms;
using QuanLyKhoApp.BUS;

namespace QuanLyKhoApp.GUI
{
    public partial class FrmImport : Form
    {
        public FrmImport()
        {
            InitializeComponent();
            LoadData();
        }

        void LoadData()
        {
            LoadComboBoxes();
            LoadHistory();
        }

        // 1. Hàm đổ dữ liệu vào các ComboBox
        void LoadComboBoxes()
        {
            // Load danh sách Sản phẩm (idSP là tên ComboBox của bạn)
            idSP.DataSource = ProductBUS.Instance.GetListProduct();
            idSP.DisplayMember = "Name";    // Hiển thị Tên
            idSP.ValueMember = "Id";        // Giá trị ngầm là Id

            // Load danh sách Nhân viên (idNV là tên ComboBox nhân viên)
            idNV.DataSource = EmployeeBUS.Instance.GetListEmployee();
            idNV.DisplayMember = "DisplayName";
            idNV.ValueMember = "Id";
        }

        // 2. Hàm Load lịch sử nhập kho (Để sửa lỗi CS0103)
        void LoadHistory()
        {
            dgvImportHistory.DataSource = BillBUS.Instance.GetBillHistory();
        }

        // 3. Sự kiện nút Xác nhận (Đã sửa các lỗi CS1503)
        // 3. Sự kiện nút Xác nhận (Đã Fix lỗi sập phần mềm)
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Kiểm tra xem đã chọn ComboBox chưa (Tránh lỗi NullReference)
                if (idNV.SelectedValue == null || idSP.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn đầy đủ Sản phẩm và Nhân viên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Dừng lại không chạy tiếp
                }

                // 2. Lấy Id và Số lượng
                int employeeId = (int)idNV.SelectedValue;
                int productId = (int)idSP.SelectedValue;
                int quantity = (int)soLuong.Value;

                // 3. XỬ LÝ LỖI ĐƠN GIÁ (Thủ phạm gây lỗi của bạn)
                decimal price = 0;

                // TryParse sẽ thử ép kiểu. Nếu ô donGia bị trống hoặc chứa chữ, nó sẽ báo lỗi nhẹ nhàng thay vì sập App
                if (!decimal.TryParse(donGia.Text, out price))
                {
                    // NẾU TRÊN GIAO DIỆN BẠN KHÔNG CÓ Ô ĐƠN GIÁ (ẩn đi): 
                    // Hãy comment 2 dòng MessageBox và return bên dưới lại, để mặc định price = 0

                    MessageBox.Show("Vui lòng nhập Đơn giá hợp lệ (không để trống, chỉ nhập số)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    donGia.Focus(); // Nháy con trỏ chuột vào ô Đơn giá
                    return;
                }

                // 4. Lưu xuống Database
                if (BillBUS.Instance.ImportProduct(employeeId, productId, quantity, price))
                {
                    MessageBox.Show("Nhập hàng thành công! Kho đã được cộng thêm số lượng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadHistory(); // Tự động làm mới bảng bên dưới
                }
                else
                {
                    MessageBox.Show("Nhập hàng thất bại! Vui lòng thử lại.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }
