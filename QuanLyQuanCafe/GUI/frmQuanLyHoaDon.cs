using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using QuanLyQuanCafe.BUS;
using QuanLyQuanCafe.Models; // Cần thư viện này để dùng TaiKhoanModel

namespace QuanLyQuanCafe.GUI
{
    public partial class frmQuanLyHoaDon : Form
    {
        private int maHDDangChon = -1;
        private DataTable dtChiTietHoaDon;

        // Khai báo biến lưu người dùng đang đăng nhập
        private readonly TaiKhoanModel currentUser;

        // Truyền user vào (mặc định null để chống lỗi)
        public frmQuanLyHoaDon(TaiKhoanModel user = null)
        {
            InitializeComponent();
            currentUser = user;

            // Làm đẹp bảng Chi Tiết bên trái
            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 65, 24);
            dgvChiTiet.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvChiTiet.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvChiTiet.ColumnHeadersHeight = 35;
            dgvChiTiet.RowTemplate.Height = 35;
            dgvChiTiet.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChiTiet.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvChiTiet.BackgroundColor = Color.White;

            DateTime today = DateTime.Now;
            dtpTuNgay.Value = new DateTime(today.Year, today.Month, 1);
            dtpDenNgay.Value = dtpTuNgay.Value.AddMonths(1).AddDays(-1);

            this.Load += FrmQuanLyHoaDon_Load;
            btnLoc.Click += (s, e) => LoadDanhSachHoaDon();
            dgvHoaDon.CellClick += DgvHoaDon_CellClick;
            btnXuatHTML.Click += BtnXuatHTML_Click;
        }

        private void FrmQuanLyHoaDon_Load(object sender, EventArgs e)
        {
            PhanQuyen(); // Gọi phân quyền TRƯỚC khi load danh sách để chốt chặt ngày tháng
            LoadDanhSachHoaDon();
        }

        private void PhanQuyen()
        {
            // Nếu là Nhân viên -> CHỈ CHO PHÉP XEM HÓA ĐƠN TRONG NGÀY
            if (currentUser != null && currentUser.VaiTro == "NhanVien")
            {
                // Ép cứng bộ lọc về ngày hôm nay
                dtpTuNgay.Value = DateTime.Now.Date;
                dtpDenNgay.Value = DateTime.Now.Date;

                // Khóa không cho thay đổi ngày và vô hiệu hóa nút Lọc
                dtpTuNgay.Enabled = false;
                dtpDenNgay.Enabled = false;
                btnLoc.Enabled = false;

                // Đổi giao diện nút cho trực quan
                btnLoc.Text = "CHỈ XEM HÔM NAY";
                btnLoc.BackColor = Color.Gray;
            }
        }

        private void LoadDanhSachHoaDon()
        {
            dgvHoaDon.DataSource = HoaDonBUS.Instance.GetListHoaDonByDate(dtpTuNgay.Value, dtpDenNgay.Value);

            // LIỀU THUỐC MẠNH NHẤT: ÉP CỨNG TỪNG PIXEL, CHO PHÉP THANH CUỘN NGANG
            if (dgvHoaDon.Columns.Count > 0)
            {
                dgvHoaDon.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                dgvHoaDon.Columns["Mã HĐ"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvHoaDon.Columns["Mã HĐ"].Width = 70;
                dgvHoaDon.Columns["Mã HĐ"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dgvHoaDon.Columns["Bàn"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvHoaDon.Columns["Bàn"].Width = 80;
                dgvHoaDon.Columns["Bàn"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dgvHoaDon.Columns["Nhân Viên"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvHoaDon.Columns["Nhân Viên"].Width = 150;

                dgvHoaDon.Columns["Khách Hàng"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvHoaDon.Columns["Khách Hàng"].Width = 170;

                dgvHoaDon.Columns["Ngày Lập"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvHoaDon.Columns["Ngày Lập"].Width = 150;
                dgvHoaDon.Columns["Ngày Lập"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                dgvHoaDon.Columns["Tổng Tiền"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvHoaDon.Columns["Tổng Tiền"].Width = 100;
                dgvHoaDon.Columns["Tổng Tiền"].DefaultCellStyle.Format = "N0";

                dgvHoaDon.Columns["Giảm Giá"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvHoaDon.Columns["Giảm Giá"].Width = 90;
                dgvHoaDon.Columns["Giảm Giá"].DefaultCellStyle.Format = "N0";

                dgvHoaDon.Columns["Thanh Toán"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvHoaDon.Columns["Thanh Toán"].Width = 120;
                dgvHoaDon.Columns["Thanh Toán"].DefaultCellStyle.Format = "N0";
                dgvHoaDon.Columns["Thanh Toán"].DefaultCellStyle.ForeColor = Color.Red;
                dgvHoaDon.Columns["Thanh Toán"].DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            }

            // Tự động load chi tiết hóa đơn đầu tiên
            if (dgvHoaDon.Rows.Count > 0)
            {
                dgvHoaDon.Rows[0].Selected = true;
                DgvHoaDon_CellClick(dgvHoaDon, new DataGridViewCellEventArgs(0, 0));
            }
            else
            {
                dgvChiTiet.DataSource = null;
                maHDDangChon = -1;
            }
        }

        private void DgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHoaDon.Rows[e.RowIndex];
                maHDDangChon = int.Parse(row.Cells["Mã HĐ"].Value.ToString());

                dtChiTietHoaDon = HoaDonBUS.Instance.GetChiTietHoaDon(maHDDangChon);

                DataTable dtHienThi = new DataTable();
                dtHienThi.Columns.Add("Tên Món");
                dtHienThi.Columns.Add("SL");
                dtHienThi.Columns.Add("Thành Tiền");

                foreach (DataRow r in dtChiTietHoaDon.Rows)
                {
                    dtHienThi.Rows.Add(r["TenMon"], r["SoLuong"], string.Format("{0:N0}", r["ThanhTien"]));
                }

                dgvChiTiet.DataSource = dtHienThi;

                // Ép cứng bảng chi tiết bên trái
                if (dgvChiTiet.Columns.Count > 0)
                {
                    dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                    dgvChiTiet.Columns["Tên Món"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                    dgvChiTiet.Columns["SL"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvChiTiet.Columns["SL"].Width = 40;
                    dgvChiTiet.Columns["SL"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dgvChiTiet.Columns["Thành Tiền"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvChiTiet.Columns["Thành Tiền"].Width = 90;
                    dgvChiTiet.Columns["Thành Tiền"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvChiTiet.Columns["Thành Tiền"].DefaultCellStyle.ForeColor = Color.Red;
                }
            }
        }

        private void BtnXuatHTML_Click(object sender, EventArgs e)
        {
            if (maHDDangChon == -1 || dtChiTietHoaDon == null || dtChiTietHoaDon.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn 1 Hóa đơn trong danh sách bên phải để xuất HTML!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataRow firstRow = dtChiTietHoaDon.Rows[0];

                string tenBan = firstRow["TenBan"].ToString();
                string nhanVien = firstRow["TenNV"].ToString();
                string khachHang = firstRow["TenKhachHang"].ToString();
                string khuyenMai = firstRow["KhuyenMai"].ToString();
                DateTime ngayLap = Convert.ToDateTime(firstRow["NgayLap"]);
                decimal tongTien = Convert.ToDecimal(firstRow["TongTien"]);
                decimal giamGia = Convert.ToDecimal(firstRow["GiamGia"]);
                decimal thanhToan = Convert.ToDecimal(firstRow["ThanhToan"]);

                string fileName = "HoaDon_Reprint_" + maHDDangChon + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".html";
                string filePath = Path.Combine(Application.StartupPath, fileName);

                string html = $@"
                <!DOCTYPE html>
                <html lang='vi'>
                <head>
                    <meta charset='UTF-8'>
                    <title>Hóa đơn #{maHDDangChon}</title>
                    <style>
                        body {{ font-family: 'Courier New', Courier, monospace; background: #e9ecef; display: flex; justify-content: center; padding: 20px; }}
                        .receipt {{ background: #fff; width: 380px; padding: 20px; box-shadow: 0 4px 8px rgba(0,0,0,0.1); }}
                        .header {{ text-align: center; border-bottom: 2px dashed #000; padding-bottom: 10px; margin-bottom: 10px; }}
                        .header h2 {{ margin: 0; color: #2d3436; font-size: 24px; }}
                        .header p {{ margin: 5px 0; font-size: 14px; color: #636e72; }}
                        .info-box {{ font-size: 14px; margin-bottom: 15px; }}
                        table {{ width: 100%; border-collapse: collapse; font-size: 14px; margin-bottom: 10px; }}
                        th, td {{ padding: 8px 0; border-bottom: 1px dashed #ddd; text-align: right; }}
                        th:first-child, td:first-child {{ text-align: left; width: 45%; }}
                        .summary {{ border-top: 2px dashed #000; padding-top: 10px; font-size: 14px; }}
                        .summary div {{ display: flex; justify-content: space-between; margin-bottom: 5px; }}
                        .total {{ font-size: 20px; font-weight: bold; color: #d63031; border-top: 1px solid #000; padding-top: 5px; margin-top: 5px; }}
                        .footer {{ text-align: center; margin-top: 20px; font-style: italic; color: #636e72; font-size: 14px; }}
                    </style>
                </head>
                <body>
                    <div class='receipt'>
                        <div class='header'>
                            <h2>CAFE NEON</h2>
                            <p>Đ/c: 123 Đường Lập Trình, TP.HCM</p>
                            <p>SĐT: 0909.123.456</p>
                            <h3 style='margin-bottom:0;'>HÓA ĐƠN BÁN HÀNG</h3>
                            <p style='font-size:12px'>(Bản in lại)</p>
                        </div>
                        
                        <div class='info-box'>
                            <b>Số HĐ:</b> #{maHDDangChon} <br>
                            <b>Ngày:</b> {ngayLap:dd/MM/yyyy HH:mm:ss} <br>
                            <b>Thu ngân:</b> {nhanVien} <br>
                            <b>Khách hàng:</b> {khachHang} <br>
                            <b>Bàn:</b> {tenBan}
                        </div>

                        <table>
                            <tr>
                                <th>Tên món</th>
                                <th style='text-align: center;'>SL</th>
                                <th>Đơn giá</th>
                                <th>T.Tiền</th>
                            </tr>";

                foreach (DataRow r in dtChiTietHoaDon.Rows)
                {
                    string tenMon = r["TenMon"].ToString();
                    string sl = r["SoLuong"].ToString();
                    string donGia = string.Format("{0:N0}", r["DonGia"]);
                    string thTien = string.Format("{0:N0}", r["ThanhTien"]);

                    html += $@"
                            <tr>
                                <td>{tenMon}</td>
                                <td style='text-align: center;'>{sl}</td>
                                <td>{donGia}</td>
                                <td>{thTien}</td>
                            </tr>";
                }

                html += $@"
                        </table>

                        <div class='summary'>
                            <div><span>Tổng tiền hàng:</span> <span>{tongTien:N0} đ</span></div>";

                if (giamGia > 0)
                {
                    html += $@"<div><span>Giảm giá ({khuyenMai}):</span> <span>- {giamGia:N0} đ</span></div>";
                }

                html += $@"
                            <div class='total'><span>ĐÃ THANH TOÁN:</span> <span>{thanhToan:N0} đ</span></div>
                        </div>

                        <div class='footer'>
                            <p>Cảm ơn quý khách và hẹn gặp lại!</p>
                            <p>Mật khẩu Wifi: <i>cafeneon123</i></p>
                        </div>
                    </div>
                </body>
                </html>";

                File.WriteAllText(filePath, html);
                Process.Start(new ProcessStartInfo { FileName = filePath, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}