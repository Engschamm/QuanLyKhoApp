using System;
using System.Windows.Forms;
using QuanLyKhoApp.BUS;

namespace QuanLyKhoApp.GUI
{
    public partial class FrmEmployee : Form
    {
        public FrmEmployee()
        {
            InitializeComponent();
            LoadData();
        }

        void LoadData()
        {
            dgvEmployee.DataSource = EmployeeBUS.Instance.GetListEmployee();
            if (dgvEmployee.Columns.Count > 0)
            {
                dgvEmployee.Columns["Id"].HeaderText = "Mã NV";
                dgvEmployee.Columns["Name"].HeaderText = "Tên Nhân Viên";
                dgvEmployee.Columns["Phone"].HeaderText = "Số Điện Thoại";
                dgvEmployee.Columns["Position"].HeaderText = "Chức Vụ";
                dgvEmployee.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        void ClearInputs() { txtId.Clear(); txtName.Clear(); txtPhone.Clear(); txtPosition.Clear(); txtName.Focus(); }

        // Nút Thêm
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string phone = txtPhone.Text;
            string pos = txtPosition.Text;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Vui lòng nhập tên nhân viên!");
                return;
            }

            if (EmployeeBUS.Instance.InsertEmployee(name, phone, pos))
            {
                MessageBox.Show("Thêm nhân viên thành công! (Mật khẩu mặc định là 1)");
                LoadData();
                ClearInputs();
            }
        }

        // Nút Sửa
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) return;

            int id = int.Parse(txtId.Text);
            if (EmployeeBUS.Instance.UpdateEmployee(id, txtName.Text, txtPhone.Text, txtPosition.Text))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) return;
            if (MessageBox.Show("Xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (EmployeeBUS.Instance.DeleteEmployee(int.Parse(txtId.Text)))
                {
                    LoadData();
                    ClearInputs();
                }
            }
        }

        private void dgvEmployee_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployee.Rows[e.RowIndex];
                txtId.Text = row.Cells["Id"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtPosition.Text = row.Cells["Position"].Value.ToString();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => ClearInputs();
    }
}