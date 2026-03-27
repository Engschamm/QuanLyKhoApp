using QuanLyKhoApp.BUS;
using System;
using System.Windows.Forms;

namespace QuanLyKhoApp.GUI
{
    public partial class FrmExport : Form
    {
        public FrmExport()
        {
            InitializeComponent();
            // Gọi hàm nạp dữ liệu ngay khi mở Form
            LoadData();
        }

        void LoadData()
        {
            LoadComboBoxes();
            LoadHistory();
        }

        private void LoadComboBoxes()
        {
            // 1. Load danh sách Sản phẩm
            cboProduct.DataSource = ProductBUS.Instance.GetListProduct();
            cboProduct.DisplayMember = "Name";
            cboProduct.ValueMember = "Id";
            cboProduct.SelectedIndex = -1; // Để trống lúc mới hiện ra

            // 2. Load danh sách Nhân viên (BẠN ĐANG THIẾU PHẦN NÀY)
            cboEmployee.DataSource = EmployeeBUS.Instance.GetListEmployee();
            cboEmployee.DisplayMember = "DisplayName"; // Tên hiển thị của nhân viên
            cboEmployee.ValueMember = "Id";
            cboEmployee.SelectedIndex = -1;
        }

        void LoadHistory()
        {
            // Load lịch sử xuất kho lên bảng
            dgvExportHistory.DataSource = BillBUS.Instance.GetBillHistory();

            // Đổi tên tiêu đề cột sang Tiếng Việt cho chuyên nghiệp
            if (dgvExportHistory.Columns.Count > 0)
            {
                dgvExportHistory.Columns["Id"].HeaderText = "Mã Phiếu";
                dgvExportHistory.Columns["Date"].HeaderText = "Ngày Xuất";
                dgvExportHistory.Columns["EmployeeName"].HeaderText = "Nhân Viên";
                dgvExportHistory.Columns["Type"].HeaderText = "Loại";
                dgvExportHistory.Columns["Date"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void cboProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kiểm tra tránh lỗi lúc mới load Form giá trị bị null
            if (cboProduct.SelectedValue != null && cboProduct.SelectedValue is int productId)
            {
                var list = ProductBUS.Instance.GetListProduct();
                var item = list.Find(p => p.Id == productId);
                if (item != null)
                {
                    lblCurrentStock.Text = $"Số lượng tồn: {item.Quantity}";
                    txtPrice.Text = item.Price.ToString();
                }
            }
        }

        private void btnConfirm_Click_1(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem đã chọn Nhân viên và Sản phẩm chưa
            if (cboEmployee.SelectedValue == null || cboProduct.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn đầy đủ Nhân viên và Sản phẩm!");
                return;
            }

            // 2. Kiểm tra số lượng nhập vào
            int qty = (int)numQuantity.Value;
            if (qty <= 0)
            {
                MessageBox.Show("Số lượng xuất phải lớn hơn 0!");
                return;
            }

            // 3. Kiểm tra đơn giá (phòng trường hợp gõ chữ vào ô giá)
            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Đơn giá không hợp lệ!");
                return;
            }

            int empId = (int)cboEmployee.SelectedValue;
            int prodId = (int)cboProduct.SelectedValue;

            // 4. Gọi nghiệp vụ Xuất kho (Trong BillBUS đã có code trừ kho rồi)
            if (BillBUS.Instance.ExportProduct(empId, prodId, qty, price))
            {
                MessageBox.Show("Xuất kho thành công!");
                LoadHistory(); // Tải lại bảng lịch sử

                // Cập nhật lại số lượng tồn trên Label ngay lập tức
                cboProduct_SelectedIndexChanged(null, null);
            }
            else
            {
                MessageBox.Show("Thất bại! Hàng trong kho không đủ để xuất.");
            }
        }
    }
}