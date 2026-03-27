using System;
using System.Windows.Forms;
using QuanLyKhoApp.BUS;

namespace QuanLyKhoApp.GUI
{
    public partial class FrmProduct : Form
    {
        public FrmProduct()
        {
            InitializeComponent();

            // Vừa vẽ form xong là bắt nó load dữ liệu ngay lập tức!
            LoadData();
        }

        // Hàm đổ dữ liệu lên DataGridView và ComboBox
        private void LoadData()
        {
            // --- 1. ĐỔ DỮ LIỆU VÀO COMBOBOX LOẠI SẢN PHẨM ---
            cboCategory.DataSource = CategoryBUS.Instance.GetListCategory();
            cboCategory.DisplayMember = "Name"; // Hiển thị Tên Loại cho người dùng xem
            cboCategory.ValueMember = "Id";     // Giữ lại Mã ID ẩn bên dưới để code xử lý

            // --- 2. ĐỔ DỮ LIỆU VÀO COMBOBOX NHÀ CUNG CẤP ---
            cboSupplier.DataSource = SupplierBUS.Instance.GetListSupplier();
            cboSupplier.DisplayMember = "Name";
            cboSupplier.ValueMember = "Id";

            // --- 3. ĐỔ DỮ LIỆU VÀO BẢNG SẢN PHẨM ---
            var list = ProductBUS.Instance.GetListProduct();
            dgvProduct.DataSource = list;

            // ========================================================
            // CHỈ THÊM ĐOẠN NÀY: LÀM ĐẸP BẢNG DỮ LIỆU SAU KHI ĐỔ XONG
            // ========================================================
            if (dgvProduct.Columns.Count > 0)
            {
                // Ẩn 2 cột chứa Số (Id) đi cho khách khỏi nhìn rối mắt
                if (dgvProduct.Columns.Contains("CategoryId")) dgvProduct.Columns["CategoryId"].Visible = false;
                if (dgvProduct.Columns.Contains("SupplierId")) dgvProduct.Columns["SupplierId"].Visible = false;

                // Viết hoa tiêu đề các cột cho chuyên nghiệp
                if (dgvProduct.Columns.Contains("Id")) dgvProduct.Columns["Id"].HeaderText = "Mã SP";
                if (dgvProduct.Columns.Contains("Name")) dgvProduct.Columns["Name"].HeaderText = "Tên Sản Phẩm";
                if (dgvProduct.Columns.Contains("CategoryName")) dgvProduct.Columns["CategoryName"].HeaderText = "Loại SP";
                if (dgvProduct.Columns.Contains("SupplierName")) dgvProduct.Columns["SupplierName"].HeaderText = "Nhà Cung Cấp";
                if (dgvProduct.Columns.Contains("Quantity")) dgvProduct.Columns["Quantity"].HeaderText = "Số Lượng";
                if (dgvProduct.Columns.Contains("Unit")) dgvProduct.Columns["Unit"].HeaderText = "Đơn Vị";

                // --- ĐỊNH DẠNG RIÊNG CHO CỘT ĐƠN GIÁ ---
                if (dgvProduct.Columns.Contains("Price"))
                {
                    dgvProduct.Columns["Price"].HeaderText = "Đơn Giá";

                    // 1. Thêm dấu phân cách hàng ngàn (N0)
                    dgvProduct.Columns["Price"].DefaultCellStyle.Format = "N0";

                    // 2. Ép số tiền căn lề phải (MiddleRight) để số thẳng hàng, dễ đọc
                    dgvProduct.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                // Thay đổi thứ tự cột (Đẩy cột Loại SP và Nhà CC lên đứng ngay sau Tên Sản Phẩm)
                if (dgvProduct.Columns.Contains("CategoryName")) dgvProduct.Columns["CategoryName"].DisplayIndex = 2;
                if (dgvProduct.Columns.Contains("SupplierName")) dgvProduct.Columns["SupplierName"].DisplayIndex = 3;
            }
        }

        // Hàm xóa trắng các ô nhập liệu sau khi thao tác xong
        private void ClearInputs()
        {
            txtId.Clear();
            txtName.Clear();
            txtQuantity.Clear();
            txtPrice.Clear();
            txtUnit.Clear();
            txtName.Focus(); // Nháy chuột sẵn vào ô Tên sản phẩm
        }

        private void FrmProduct_Load(object sender, EventArgs e)
        {
            // Hàm này trống cứ kệ nó
        }

        // Sự kiện bấm nút Thêm
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // =========================================================================
                // 1. CHẶN LỖI THÊM TRÙNG (FIX LỖI CLICK TỪ BẢNG)
                // =========================================================================
                if (!string.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("Sản phẩm này đã có trong hệ thống!\n\n- Để sửa thông tin: Bấm nút 'Sửa'.\n- Để nhập hàng vào kho: Quét sang trang 'Nhập kho'.\n- Để tạo sản phẩm mới tinh: Bấm nút 'Làm mới' trước khi Thêm.",
                                    "Cảnh báo Logic", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Dừng lại ngay, không cho tạo mới
                }

                // 2. Kiểm tra xem người dùng đã chọn Loại SP và Nhà cung cấp chưa
                if (cboCategory.SelectedValue == null || cboSupplier.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn đầy đủ Loại sản phẩm và Nhà cung cấp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. Lấy dữ liệu từ các ô nhập liệu
                string name = txtName.Text;

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Vui lòng nhập tên sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return;
                }

                int categoryId = Convert.ToInt32(cboCategory.SelectedValue);
                int supplierId = Convert.ToInt32(cboSupplier.SelectedValue);
                string unit = txtUnit.Text;

                // =========================================================================
                // 4. FIX LỖI CRASH TIỀN TỆ (Tẩy trang dấu chấm trước khi Parse)
                // =========================================================================
                string cleanPrice = txtPrice.Text.Replace(".", "").Replace(",", "");
                string cleanQuantity = txtQuantity.Text.Replace(".", "").Replace(",", "");

                int quantity = int.Parse(cleanQuantity);
                decimal price = decimal.Parse(cleanPrice);

                // 5. Gọi hàm từ lớp BUS để đẩy xuống Database
                if (ProductBUS.Instance.InsertProduct(name, categoryId, supplierId, quantity, price, unit))
                {
                    MessageBox.Show("Thêm sản phẩm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Thêm thất bại. Vui lòng kiểm tra lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Số lượng và Đơn giá phải là số hợp lệ (không chứa chữ)!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Kiểm tra xem người dùng có click vào một dòng hợp lệ không (tránh click nhầm vào thanh tiêu đề của bảng)
            if (e.RowIndex >= 0)
            {
                // 2. Lấy ra cái dòng mà người dùng vừa click vào
                DataGridViewRow row = dgvProduct.Rows[e.RowIndex];

                // 3. Hút dữ liệu từ các cột của dòng đó bắn lên các ô TextBox
                // Lưu ý: Chữ trong ngoặc kép "Id", "Name"... là tên thuộc tính mà DataGridView tự tạo dựa theo file ProductDTO của bạn
                txtId.Text = row.Cells["Id"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();

                // Bắn dữ liệu lên ComboBox (Nó sẽ tự động tìm đúng Loại SP và Nhà cung cấp để hiển thị)
                cboCategory.SelectedValue = row.Cells["CategoryId"].Value;
                cboSupplier.SelectedValue = row.Cells["SupplierId"].Value;

                txtQuantity.Text = row.Cells["Quantity"].Value.ToString();

                // Mẹo nhỏ: Ép kiểu giá tiền về số nguyên cho nó mất mấy số lẻ .00 đằng sau nhìn cho đẹp
                decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                txtPrice.Text = Math.Round(price, 0).ToString();

                txtUnit.Text = row.Cells["Unit"].Value.ToString();

                // ==========================================================
                // KHÓA Ô SỐ LƯỢNG LẠI (CẤM SỬA KHI ĐANG Ở CHẾ ĐỘ XEM/SỬA)
                // ==========================================================
                txtQuantity.Enabled = false;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ClearInputs(); // Gọi lại hàm xóa trắng mình đã viết sẵn

            // ==========================================================
            // MỞ KHÓA Ô SỐ LƯỢNG ĐỂ NGƯỜI DÙNG NHẬP CHO SẢN PHẨM MỚI
            // ==========================================================
            txtQuantity.Enabled = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem đã chọn sản phẩm nào chưa (Dựa vào ô ID có chữ hay không)
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm từ danh sách bên dưới để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hỏi lại cho chắc ăn
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Lấy ID để xóa
                int id = int.Parse(txtId.Text);

                // Gọi BUS để xóa
                if (ProductBUS.Instance.DeleteProduct(id))
                {
                    MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadData(); // Load lại bảng

                    // Nhớ mở khóa lại ô số lượng phòng trường hợp họ muốn thêm mới ngay sau khi xóa
                    txtQuantity.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Có thể sản phẩm này đã được sử dụng trong hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem đã chọn sản phẩm chưa
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm từ danh sách bên dưới để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Lấy toàn bộ dữ liệu từ các ô nhập liệu
                int id = int.Parse(txtId.Text); // Khác với nút Thêm là phải có ID
                string name = txtName.Text;

                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Vui lòng nhập tên sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtName.Focus();
                    return;
                }

                if (cboCategory.SelectedValue == null || cboSupplier.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn đầy đủ Loại sản phẩm và Nhà cung cấp!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int categoryId = Convert.ToInt32(cboCategory.SelectedValue);
                int supplierId = Convert.ToInt32(cboSupplier.SelectedValue);
                string unit = txtUnit.Text;

                // =========================================================================
                // FIX LỖI CRASH Ở NÚT SỬA DO DẤU CHẤM HÀNG NGÀN CỦA ĐƠN GIÁ
                // =========================================================================
                string cleanQuantity = txtQuantity.Text.Replace(".", "").Replace(",", "");
                string cleanPrice = txtPrice.Text.Replace(".", "").Replace(",", "");

                int quantity = int.Parse(cleanQuantity);
                decimal price = decimal.Parse(cleanPrice);

                // 3. Gọi hàm Update từ BUS
                if (ProductBUS.Instance.UpdateProduct(id, name, categoryId, supplierId, quantity, price, unit))
                {
                    MessageBox.Show("Cập nhật thông tin sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadData(); // Cập nhật lại bảng

                    // Reset lại trạng thái ô nhập liệu
                    txtQuantity.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại. Vui lòng kiểm tra lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Số lượng và Đơn giá phải là số hợp lệ!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text;

            // Nếu ô tìm kiếm trống, load lại toàn bộ dữ liệu
            if (string.IsNullOrEmpty(keyword))
            {
                LoadData();
            }
            else
            {
                // Nếu có chữ, gọi hàm tìm kiếm và đổ vào bảng
                dgvProduct.DataSource = ProductBUS.Instance.SearchProductByName(keyword);
            }
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
            // Nếu người dùng xóa trắng ô thì không làm gì cả
            if (string.IsNullOrEmpty(txtPrice.Text)) return;

            // 1. Lọc bỏ hết dấu chấm, phẩy cũ để lấy ra con số "sạch"
            string rawNumber = txtPrice.Text.Replace(".", "").Replace(",", "");

            decimal number;
            // 2. Kiểm tra xem người dùng có gõ đúng số không (tránh gõ chữ a, b, c)
            if (decimal.TryParse(rawNumber, out number))
            {
                // 3. Tạm tắt sự kiện để tránh bị lặp vô hạn làm đơ máy
                txtPrice.TextChanged -= txtPrice_TextChanged;

                // 4. Format lại số có dấu chấm hàng ngàn (VD: 34.990.000)
                txtPrice.Text = number.ToString("N0");

                // 5. Đẩy con trỏ chuột về cuối dòng để gõ số tiếp theo không bị nhảy lung tung
                txtPrice.SelectionStart = txtPrice.Text.Length;

                // 6. Bật lại sự kiện
                txtPrice.TextChanged += txtPrice_TextChanged;
            }
        }
    }
}