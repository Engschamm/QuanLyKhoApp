using Guna.UI2.WinForms;
using QuanLyKhoApp.BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyKhoApp.GUI; // Đã có thư viện này để gọi các Form trong folder GUI

namespace QuanLyKhoApp
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text;
            string pass = txtPassword.Text;

            // Gọi lớp BUS để kiểm tra
            if (EmployeeBUS.Instance.Login(user, pass))
            {
                // ĐĂNG NHẬP THÀNH CÔNG: Xử lý chuyển Form
                this.Hide(); // 1. Tạm ẩn Form Đăng nhập đi

                FrmMain frm = new FrmMain(); // 2. Khởi tạo Form Main (từ thư mục GUI)
                frm.ShowDialog(); // 3. Hiển thị Form Main lên và chờ người dùng thao tác

                this.Close(); // 4. Sau khi tắt Form Main, dòng này sẽ chạy để tắt hẳn chương trình
            }
            else
            {
                // ĐĂNG NHẬP THẤT BẠI
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu. Vui lòng thử lại!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            // Tự động nháy con trỏ ở ô nhập tài khoản
            txtUsername.Focus();
        }
    }
}