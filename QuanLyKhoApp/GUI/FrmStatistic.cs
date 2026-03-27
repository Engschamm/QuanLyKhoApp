using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms; 
using QuanLyKhoApp.DAL;
using System.Data;

namespace QuanLyKhoApp.GUI
{
    public partial class FrmStatistic : Form
    {
        public FrmStatistic()
        {
            InitializeComponent();
        }

        private void FrmStatistic_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private void btnViewReport_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy dữ liệu từ DAL (Bạn dùng BillDAL hoặc BillBUS đều được)
                DataTable dt = BillDAL.Instance.GetStatistic(dtpFrom.Value, dtpTo.Value);

                // 2. Thiết lập cho ReportViewer
                reportViewer1.LocalReport.DataSources.Clear();

                // 3. ĐỔ DỮ LIỆU (Chỗ này cực kỳ quan trọng nè!)
                // Thay "dtStatistic" cũ bằng "DataSet1" đúng như bạn vừa kiểm tra
                ReportDataSource rds = new ReportDataSource("DataSet1", dt);
                reportViewer1.LocalReport.DataSources.Add(rds);

                // 4. Đường dẫn file (Đảm bảo tên file .rdlc của bạn đúng nhé)
                reportViewer1.LocalReport.ReportPath = "rptStatistic.rdlc";

                // 5. Hiển thị
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
    }
    }

