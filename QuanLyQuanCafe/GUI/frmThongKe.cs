using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuanLyQuanCafe.BUS;

namespace QuanLyQuanCafe.GUI
{
    public partial class frmThongKe : Form
    {
        public frmThongKe()
        {
            InitializeComponent();

            // Mặc định load thống kê của tháng hiện tại
            SetThangNay();

            this.Load += (s, e) => LoadThongKe();

            btnLoc.Click += (s, e) => LoadThongKe();

            btnHomNay.Click += (s, e) => {
                dtpTuNgay.Value = DateTime.Now.Date;
                dtpDenNgay.Value = DateTime.Now.Date;
                LoadThongKe();
            };

            btnThangNay.Click += (s, e) => {
                SetThangNay();
                LoadThongKe();
            };

            FormatCharts();
        }

        private void SetThangNay()
        {
            DateTime today = DateTime.Now;
            dtpTuNgay.Value = new DateTime(today.Year, today.Month, 1);
            dtpDenNgay.Value = dtpTuNgay.Value.AddMonths(1).AddDays(-1);
        }

        // ====== LÀM ĐẸP BIỂU ĐỒ TẠI ĐÂY ======
        private void FormatCharts()
        {
            // 1. Format Biểu đồ Doanh Thu (Dạng Cột - Column)
            chartDoanhThu.Titles.Clear();
            chartDoanhThu.Titles.Add(new Title("BIỂU ĐỒ DOANH THU THEO NGÀY", Docking.Top, new Font("Segoe UI", 14, FontStyle.Bold), Color.FromArgb(45, 52, 54)));

            ChartArea areaDT = chartDoanhThu.ChartAreas[0];
            areaDT.BackColor = Color.White;
            areaDT.AxisX.MajorGrid.Enabled = false; // Tắt lưới dọc
            areaDT.AxisY.MajorGrid.LineColor = Color.LightGray; // Lưới ngang màu nhạt
            areaDT.AxisY.MajorGrid.LineDashStyle = ChartDashStyle.Dash;
            areaDT.AxisX.LabelStyle.Font = new Font("Segoe UI", 10);
            areaDT.AxisY.LabelStyle.Font = new Font("Segoe UI", 10);
            areaDT.AxisY.LabelStyle.Format = "{0:N0}"; // Format tiền
            chartDoanhThu.Legends[0].Enabled = false; // Ẩn ghi chú vì đã có tiêu đề
            chartDoanhThu.BorderlineColor = Color.Transparent;

            // 2. Format Biểu đồ Top Món (Dạng Vòng tròn - Doughnut)
            chartTopMon.Titles.Clear();
            chartTopMon.Titles.Add(new Title("TOP 5 MÓN BÁN CHẠY", Docking.Top, new Font("Segoe UI", 14, FontStyle.Bold), Color.FromArgb(45, 52, 54)));

            ChartArea areaTop = chartTopMon.ChartAreas[0];
            areaTop.BackColor = Color.White;
            chartTopMon.Legends[0].Font = new Font("Segoe UI", 10);
            chartTopMon.Legends[0].Docking = Docking.Bottom;
            chartTopMon.Legends[0].Alignment = StringAlignment.Center;
            chartTopMon.Palette = ChartColorPalette.Pastel; // Bảng màu đẹp
            chartTopMon.BorderlineColor = Color.Transparent;
        }

        private void LoadThongKe()
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddSeconds(-1); // Lấy hết ngày kết thúc

            // 1. Load Tổng Quan
            DataTable dtTongQuan = ThongKeBUS.Instance.GetTongQuan(tuNgay, denNgay);
            if (dtTongQuan.Rows.Count > 0)
            {
                lblTongDon.Text = dtTongQuan.Rows[0]["TongDon"].ToString() + " đơn";
                decimal tongDoanhThu = Convert.ToDecimal(dtTongQuan.Rows[0]["TongDoanhThu"]);
                lblTongDoanhThu.Text = tongDoanhThu.ToString("N0") + " đ";
            }

            // 2. Vẽ biểu đồ Doanh Thu
            DataTable dtDoanhThu = ThongKeBUS.Instance.GetDoanhThuTheoNgay(tuNgay, denNgay);
            chartDoanhThu.Series.Clear();
            Series seriesDT = new Series("DoanhThu");
            seriesDT.ChartType = SeriesChartType.Column; // Biểu đồ cột
            seriesDT.Color = Color.FromArgb(9, 132, 227); // Màu xanh dương nhạt
            seriesDT.BorderWidth = 0;
            seriesDT.IsValueShownAsLabel = true; // Hiện số tiền trên cột
            seriesDT.LabelFormat = "{0:N0}";
            seriesDT.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            seriesDT.LabelForeColor = Color.FromArgb(45, 52, 54);

            foreach (DataRow row in dtDoanhThu.Rows)
            {
                DateTime ngay = Convert.ToDateTime(row["Ngay"]);
                decimal doanhThu = Convert.ToDecimal(row["DoanhThu"]);
                seriesDT.Points.AddXY(ngay.ToString("dd/MM"), doanhThu);
            }
            chartDoanhThu.Series.Add(seriesDT);

            // 3. Vẽ biểu đồ Top Món Ăn
            DataTable dtTopMon = ThongKeBUS.Instance.GetTopMonBanChay(tuNgay, denNgay);
            chartTopMon.Series.Clear();
            Series seriesTop = new Series("TopMon");
            seriesTop.ChartType = SeriesChartType.Doughnut; // Biểu đồ bánh khuyết
            seriesTop.IsValueShownAsLabel = true;
            seriesTop.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            seriesTop.LabelForeColor = Color.White;
            seriesTop["PieLabelStyle"] = "Inside";
            seriesTop["DoughnutRadius"] = "50"; // Độ dày của vành bánh

            foreach (DataRow row in dtTopMon.Rows)
            {
                string tenMon = row["TenMon"].ToString();
                int soLuong = Convert.ToInt32(row["TongSoLuong"]);
                seriesTop.Points.AddXY(tenMon, soLuong);
            }
            chartTopMon.Series.Add(seriesTop);
        }
    }
}