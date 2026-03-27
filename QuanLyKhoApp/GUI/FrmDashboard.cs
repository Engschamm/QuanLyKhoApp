using QuanLyKhoApp.DAL;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyKhoApp.GUI
{
    public partial class FrmDashboard : Form
    {
        public FrmDashboard()
        {
            InitializeComponent();
        }

        private void FrmDashboard_Load(object sender, EventArgs e)
        {
            LoadRealDataToCards();
            LoadBarChart();
            LoadPieChart();
        }

        // 1. ĐỔ DỮ LIỆU THẬT VÀO 3 THẺ SỐ LIỆU
        void LoadRealDataToCards()
        {
            lblTotalProduct.Text = ProductDAL.Instance.GetTotalProducts().ToString();

            // Định dạng tiền tệ VNĐ
            decimal totalValue = ProductDAL.Instance.GetTotalInventoryValue();
            lblTotalValue.Text = totalValue.ToString("N0") + " VNĐ";

            lblTotalEmployee.Text = EmployeeDAL.Instance.GetTotalEmployees().ToString();
        }

        // 2. VẼ BIỂU ĐỒ CỘT (TOP 5 SẢN PHẨM)
        // 2. VẼ BIỂU ĐỒ CỘT (TOP 5 SẢN PHẨM)
        void LoadBarChart()
        {
            DataTable dtBar = ProductDAL.Instance.GetTopStockChart();

            chartTopStock.DataSource = dtBar;
            chartTopStock.Series.Clear();
            chartTopStock.Titles.Clear();
            chartTopStock.Titles.Add("TOP 5 SẢN PHẨM TỒN KHO NHIỀU NHẤT").Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            Series seriesBar = new Series("Số lượng tồn");
            seriesBar.ChartType = SeriesChartType.Column;
            seriesBar.XValueMember = "Name";
            seriesBar.YValueMembers = "Quantity";
            seriesBar.IsValueShownAsLabel = true;
            seriesBar.Palette = ChartColorPalette.Excel;

            // --- LÀM TRONG SUỐT & XÓA LƯỚI CHO BIỂU ĐỒ CỘT ---
            chartTopStock.BackColor = Color.Transparent;
            chartTopStock.ChartAreas[0].BackColor = Color.Transparent;
            chartTopStock.Legends[0].BackColor = Color.Transparent;
            chartTopStock.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
            chartTopStock.ChartAreas[0].AxisY.MajorGrid.Enabled = false;

            // TUYỆT CHIÊU FIX LỖI CHỮ BỊ ĐÈ: Nghiêng chữ 45 độ
            chartTopStock.ChartAreas[0].AxisX.LabelStyle.Angle = -45;
            chartTopStock.ChartAreas[0].AxisX.Interval = 1;

            chartTopStock.Series.Add(seriesBar);
        }

        // 3. VẼ BIỂU ĐỒ TRÒN (TỶ LỆ THEO LOẠI SẢN PHẨM)
        void LoadPieChart()
        {
            DataTable dtPie = ProductDAL.Instance.GetCategoryRatio();

            chartCategoryRatio.DataSource = dtPie;
            chartCategoryRatio.Series.Clear();
            chartCategoryRatio.Titles.Clear();
            chartCategoryRatio.Titles.Add("TỶ LỆ HÀNG TỒN THEO LOẠI").Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            Series seriesPie = new Series("Tỷ lệ");
            seriesPie.ChartType = SeriesChartType.Pie;
            seriesPie.XValueMember = "Name";
            seriesPie.YValueMembers = "TotalQuantity";
            seriesPie.IsValueShownAsLabel = true;
            seriesPie.Label = "#PERCENT{P0}";
            seriesPie.LegendText = "#VALX";

            // --- LÀM TRONG SUỐT CHO BIỂU ĐỒ TRÒN ---
            // Phải gọi đúng tên chartCategoryRatio nhé!
            chartCategoryRatio.BackColor = Color.Transparent;
            chartCategoryRatio.ChartAreas[0].BackColor = Color.Transparent;
            chartCategoryRatio.Legends[0].BackColor = Color.Transparent;

            chartCategoryRatio.Series.Add(seriesPie);
        }
    }
}