using System;
using System.Windows.Forms;
using QuanLyKhoApp.BUS;

namespace QuanLyKhoApp.GUI
{
    public partial class FrmSupplier : Form
    {
        public FrmSupplier()
        {
            InitializeComponent();
            LoadData();
        }

        void LoadData()
        {
            dgvSupplier.DataSource = SupplierBUS.Instance.GetListSupplier();
            if (dgvSupplier.Columns.Count > 0)
            {
                dgvSupplier.Columns["Id"].HeaderText = "Mã NCC";
                dgvSupplier.Columns["Name"].HeaderText = "Tên Nhà Cung Cấp";
                dgvSupplier.Columns["Phone"].HeaderText = "Số Điện Thoại";
                dgvSupplier.Columns["Address"].HeaderText = "Địa Chỉ";
                dgvSupplier.Columns["Name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        void ClearInputs() { txtId.Clear(); txtName.Clear(); txtPhone.Clear(); txtAddress.Clear(); txtName.Focus(); }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) return;
            if (SupplierBUS.Instance.InsertSupplier(txtName.Text, txtPhone.Text, txtAddress.Text))
            {
                MessageBox.Show("Thêm thành công!");
                LoadData();
                ClearInputs();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) return;
            int id = int.Parse(txtId.Text);
            if (SupplierBUS.Instance.UpdateSupplier(id, txtName.Text, txtPhone.Text, txtAddress.Text))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
                ClearInputs();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) return;
            if (MessageBox.Show("Bạn chắc chắn muốn xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = int.Parse(txtId.Text);
                if (SupplierBUS.Instance.DeleteSupplier(id))
                {
                    LoadData();
                    ClearInputs();
                }
                else MessageBox.Show("Xóa thất bại! Nhà cung cấp này có thể đang liên kết với sản phẩm.");
            }
        }

        private void dgvSupplier_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSupplier.Rows[e.RowIndex];
                txtId.Text = row.Cells["Id"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => ClearInputs();

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvSupplier_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSupplier.Rows[e.RowIndex];
                txtId.Text = row.Cells["Id"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
            }
        }
    }
}
