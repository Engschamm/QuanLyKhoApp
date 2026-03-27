using System;
using System.Windows.Forms;
using QuanLyKhoApp.BUS;

namespace QuanLyKhoApp.GUI
{
    public partial class FrmCategory : Form
    {
        public FrmCategory()
        {
            InitializeComponent();
            LoadData(); // Load dữ liệu ngay khi mở form
        }

        // 1. Hàm tải dữ liệu lên bảng
        private void LoadData()
        {
            dgvCategory.DataSource = CategoryBUS.Instance.GetListCategory();

            // Chỉnh tiêu đề cho đẹp
            if (dgvCategory.Columns.Count > 0)
            {
                dgvCategory.Columns["Id"].HeaderText = "Mã Loại";
                dgvCategory.Columns["Name"].HeaderText = "Tên Loại Sản Phẩm";
                dgvCategory.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        // 2. Hàm xóa trắng ô nhập liệu
        private void ClearInputs()
        {
            txtId.Clear();
            txtName.Clear();
            txtName.Focus();
        }

        // 3. Sự kiện Click vào bảng -> Chữ bay lên TextBox
        private void dgvCategory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategory.Rows[e.RowIndex];
                txtId.Text = row.Cells["Id"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
            }
        }

        // 4. Nút Thêm
        private void btnAdd_Click(object sender, EventArgs e)
        {
           
        }

        // 5. Nút Sửa
        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm cần sửa!");
                return;
            }

            int id = int.Parse(txtId.Text);
            string name = txtName.Text;

            if (CategoryBUS.Instance.UpdateCategory(id, name))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
                ClearInputs();
            }
        }

        // 6. Nút Xóa
        private void btnDelete_Click_1(object sender, EventArgs e)
    {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm cần xóa!");
                return;
            }

            if (MessageBox.Show("Xóa loại này có thể ảnh hưởng đến các sản phẩm liên quan. Bạn chắc chứ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                int id = int.Parse(txtId.Text);
                if (CategoryBUS.Instance.DeleteCategory(id))
                {
                    MessageBox.Show("Xóa thành công!");
                    LoadData();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Không thể xóa vì đã có sản phẩm thuộc loại này!");
                }
            }
        }

        // 7. Nút Làm mới
        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            string name = txtName.Text;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Vui lòng nhập tên loại sản phẩm!");
                return;
            }

            if (CategoryBUS.Instance.InsertCategory(name))
            {
                MessageBox.Show("Thêm loại sản phẩm thành công!");
                LoadData();
                ClearInputs();
            }
        }


    }
}