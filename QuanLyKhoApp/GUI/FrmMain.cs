using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms; // Đảm bảo đã có cái này để dùng Guna2Button

namespace QuanLyKhoApp.GUI
{
    public partial class FrmMain : Form
    {
        // 1. Biến quản lý form con đang mở
        private Form currentFormChild;

        // 2. Biến để lưu nút hiện tại đang được nhấn (để đổi màu highlight)
        private Guna2Button currentBtn;

        public FrmMain()
        {
            InitializeComponent();
            // Tự động nhấn nút Tổng Quan (Giả sử nút đó tên là btnDashboard)
            btnDashboard.PerformClick();
        }

        // 3. Hàm xử lý nhúng Form con vào pnlBody (Khu vực ở giữa)
        private void OpenChildForm(Form childForm, object btnSender)
        {
            // Hiệu ứng đổi màu nút khi click
            ActivateButton(btnSender);

            // Nếu đang có một form nào đó mở sẵn, thì đóng nó lại để giải phóng bộ nhớ
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }

            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlBody.Controls.Add(childForm);
            pnlBody.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();

            // Cập nhật tiêu đề trang (nếu bạn có một cái Label tên lblTitle ở trên cùng)
            // lblTitle.Text = childForm.Text; 
        }

        // 4. Hàm làm nổi bật nút đang chọn
        // Hàm làm nổi bật nút đang chọn (Chỉ đổi màu chữ thành trắng)
        private void ActivateButton(object btnSender)
        {
            if (btnSender != null)
            {
                if (currentBtn != (Guna2Button)btnSender)
                {
                    DisableButton();
                    currentBtn = (Guna2Button)btnSender;

                    // CHỈ ĐỔI MÀU CHỮ SANG TRẮNG, KHÔNG ĐỔI FONT HAY NỀN
                    currentBtn.ForeColor = Color.White;
                }
            }
        }

        // Trả các nút về trạng thái bình thường (Chữ đen)
        private void DisableButton()
        {
            foreach (Control previousBtn in pnlMenu.Controls)
            {
                if (previousBtn is Guna2Button btn)
                {
                    // TRẢ MÀU CHỮ VỀ ĐEN (Hoặc màu gốc bạn đang dùng)
                    btn.ForeColor = Color.Black;
                }
            }
        }

        // =========================================================
        // 5. CÁC SỰ KIỆN CLICK NÚT MENU
        // =========================================================
        // 1. Bấm nút Tổng quan (Dashboard)
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            // Mở Form Dashboard mà chúng ta vừa thiết kế
            OpenChildForm(new FrmDashboard(), sender);
        }

        // Bấm nút Sản phẩm
        private void btnProduct_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmProduct(), sender);
        }

        // Bấm nút Loại sản phẩm
        private void btnCategory_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmCategory(), sender);
        }

        // Bấm nút Nhà cung cấp
        private void btnSupplier_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmSupplier(), sender);
        }

        // Bấm nút Nhập kho
        // Bấm nút Nhập kho
        private void btnImport_Click(object sender, EventArgs e)
        {
            // Thay vì hiện thông báo, chúng ta mở Form Nhập kho lên
            OpenChildForm(new FrmImport(), sender);
        }

        // Bấm nút Xuất kho
        private void btnExport_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmExport(), sender);
        }
        private void btnEmployee_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmEmployee(), sender);
        }

        // Bấm nút Đăng xuất
        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Hỏi cho chắc ăn để tránh khách bấm nhầm
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?", "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Tuyệt chiêu "Tái sinh": Khởi động lại toàn bộ app. 
                // Lệnh này sẽ tự động đóng mọi thứ và mở lại cái Form đầu tiên (Form Đăng Nhập) cực kỳ sạch sẽ!
                Application.Restart();
            }
        }
        // Bấm nút Thống kê báo cáo
        private void btnStatistic_Click(object sender, EventArgs e)
        {
            // Mở Form Thống kê (RDLC) mà chúng ta vừa làm
            OpenChildForm(new FrmStatistic(), sender);
        }

        // Nút X (Thoát chương trình) ở góc trên bên phải nếu bạn tự làm thanh tiêu đề
        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}