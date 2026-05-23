using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using QuanLyQuanCafe.BUS;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.GUI
{
    public partial class frmBanHang : Form
    {
        private Ban banDangChon = null;
        private MonAn monDangChon = null;
        private readonly TaiKhoanModel currentUser;
        private bool isPhaCheMode = false;
        private System.Windows.Forms.Timer refreshTimer;

        public frmBanHang(TaiKhoanModel user = null)
        {
            InitializeComponent();
            currentUser = user;

            // Nhận diện tài khoản Pha Chế
            if (currentUser != null && currentUser.BoPhan == "Pha Chế") isPhaCheMode = true;

            btnThemMon.Click += BtnThemMon_Click;
            btnXoaMon.Click += BtnXoaMon_Click;
            btnThanhToan.Click += BtnThanhToan_Click;
            nmrGiamGia.ValueChanged += (s, e) => TinhTongTien();
        }

        private void FrmBanHang_Load(object sender, EventArgs e)
        {
            LoadDanhSachBan();
            LoadLoaiMonAn();

            if (isPhaCheMode)
            {
                lblTitleMenu.Text = "📋 THỰC ĐƠN (CHỈ XEM)";
                btnThanhToan.Text = "✅ ĐÃ PHA XONG";
                btnThanhToan.BackColor = Color.Teal;

                // ĐÃ FIX: Ẩn nút Thêm và ô nhập số lượng đi để tránh bị thừa
                btnThemMon.Visible = false;
                nmrSoLuong.Visible = false;

                // Cứ 5 giây tải lại danh sách chờ pha chế 1 lần
                refreshTimer = new System.Windows.Forms.Timer { Interval = 5000 };
                refreshTimer.Tick += (s, ev) => { if (banDangChon == null) LoadDanhSachBan(); };
                refreshTimer.Start();
            }
        }

        private void LoadDanhSachBan()
        {
            flpBan.Controls.Clear();
            List<Ban> banList;

            if (isPhaCheMode)
            {
                lblTitleBan.Text = "⏳ THỨ TỰ ĐƠN CHỜ";
                banList = BanHangBUS.Instance.GetListBanChoPhaChe();
            }
            else
            {
                lblTitleBan.Text = "🏠 DANH SÁCH BÀN";
                banList = BanHangBUS.Instance.GetListBan();
            }

            foreach (Ban item in banList)
            {
                Button btn = new Button() { Width = 85, Height = 85, Tag = item, FlatStyle = FlatStyle.Flat };

                if (isPhaCheMode)
                {
                    btn.Text = item.TenBan + "\n(Đang chờ)";
                    btn.BackColor = Color.FromArgb(253, 203, 110);
                }
                else
                {
                    btn.Text = item.TenBan + Environment.NewLine + (item.TrangThai == "Trong" ? "Trống" : "Có Khách");
                    btn.BackColor = item.TrangThai == "Trong" ? Color.FromArgb(0, 184, 148) : Color.FromArgb(255, 118, 117);
                }

                btn.ForeColor = Color.White;
                btn.Click += BtnBan_Click;
                flpBan.Controls.Add(btn);
            }
        }

        private void ShowBill(int maBan)
        {
            lsvBill.Items.Clear();
            int maHD = BanHangBUS.Instance.GetUnpaidBillIDByTable(maBan);
            if (maHD != -1)
            {
                DataTable dt = BanHangBUS.Instance.GetListBillInfo(maHD);
                foreach (DataRow row in dt.Rows)
                {
                    ListViewItem item = new ListViewItem(row["TenMon"].ToString());
                    item.SubItems.Add(row["SoLuong"].ToString());
                    item.SubItems.Add(Convert.ToDecimal(row["DonGia"]).ToString("N0"));
                    item.SubItems.Add(Convert.ToDecimal(row["ThanhTien"]).ToString("N0"));
                    lsvBill.Items.Add(item);
                }
            }
            TinhTongTien();
        }

        private void BtnBan_Click(object sender, EventArgs e)
        {
            banDangChon = (sender as Button).Tag as Ban;
            lblTitleBill.Text = "🧾 HÓA ĐƠN - " + banDangChon.TenBan.ToUpper();
            ShowBill(banDangChon.MaBan);
        }

        private void BtnThemMon_Click(object sender, EventArgs e)
        {
            if (banDangChon == null || monDangChon == null) return;
            if (isPhaCheMode) { MessageBox.Show("Pha chế chỉ được làm đồ, không được gọi món!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            int maNV = (currentUser != null) ? currentUser.Id : 1;
            int maHD = BanHangBUS.Instance.GetUnpaidBillIDByTable(banDangChon.MaBan);

            if (maHD == -1)
            {
                BanHangBUS.Instance.InsertBill(banDangChon.MaBan, maNV);
                BanHangBUS.Instance.UpdateTrangThaiBan(banDangChon.MaBan, "DangSuDung");
                maHD = BanHangBUS.Instance.GetUnpaidBillIDByTable(banDangChon.MaBan);
                LoadDanhSachBan();
            }

            BanHangBUS.Instance.InsertBillInfo(maHD, monDangChon.MaMon, (int)nmrSoLuong.Value, monDangChon.Gia);
            ShowBill(banDangChon.MaBan);
        }

        private void TinhTongTien()
        {
            decimal tong = 0;
            foreach (ListViewItem item in lsvBill.Items)
                tong += decimal.Parse(item.SubItems[3].Text.Replace(",", "").Replace(".", ""));

            decimal sauGiam = tong - (tong * nmrGiamGia.Value / 100);
            lblTongTien.Text = "Tổng: " + sauGiam.ToString("N0") + " đ";
        }

        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            if (banDangChon == null) return;
            int maHD = BanHangBUS.Instance.GetUnpaidBillIDByTable(banDangChon.MaBan);
            if (maHD == -1) return;

            // Chức năng hoàn thành đồ của Pha Chế
            if (isPhaCheMode)
            {
                if (MessageBox.Show($"Xác nhận đã pha chế xong đồ uống cho {banDangChon.TenBan}?", "Hoàn thành", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    BanHangBUS.Instance.CapNhatTrangThaiPhaChe(maHD);
                    MessageBox.Show("Đã xong! Bạn có thể báo khách ra nhận đồ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    banDangChon = null;
                    lsvBill.Items.Clear();
                    lblTongTien.Text = "Tổng: 0 đ";
                    lblTitleBill.Text = "🧾 CHI TIẾT HÓA ĐƠN";
                    LoadDanhSachBan();
                }
                return;
            }

            // Chức năng thanh toán của Order / Thu Ngân
            decimal tong = 0;
            foreach (ListViewItem item in lsvBill.Items)
                tong += decimal.Parse(item.SubItems[3].Text.Replace(",", "").Replace(".", ""));

            decimal sauGiam = tong - (tong * nmrGiamGia.Value / 100);

            if (MessageBox.Show($"Thanh toán {banDangChon.TenBan}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (BanHangBUS.Instance.ThanhToanHoaDon(maHD, tong, nmrGiamGia.Value, sauGiam))
                {
                    BanHangBUS.Instance.UpdateTrangThaiBan(banDangChon.MaBan, "Trong");
                    MessageBox.Show("Thanh toán thành công!");
                    LoadDanhSachBan();
                    lsvBill.Items.Clear();
                    banDangChon = null;
                    lblTongTien.Text = "Tổng: 0 đ";
                }
            }
        }

        private void LoadLoaiMonAn()
        {
            cbLoaiMon.DataSource = BanHangBUS.Instance.GetListLoaiMonAn();
            cbLoaiMon.DisplayMember = "TenLoai";
            cbLoaiMon.ValueMember = "MaLoai";
        }

        private void CbLoaiMon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbLoaiMon.SelectedItem is LoaiMonAn selected) LoadMonAnTheoLoai(selected.MaLoai);
        }

        private void LoadMonAnTheoLoai(int idLoai)
        {
            flpMonAn.Controls.Clear();
            foreach (MonAn item in BanHangBUS.Instance.GetListMonAnByLoai(idLoai))
            {
                Button btn = new Button() { Width = 150, Height = 140, Tag = item, BackColor = Color.White };
                btn.Text = item.TenMon + Environment.NewLine + item.Gia.ToString("N0") + " đ";
                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.ForeColor = Color.FromArgb(45, 52, 54);
                btn.TextAlign = ContentAlignment.BottomCenter;
                btn.TextImageRelation = TextImageRelation.ImageAboveText;
                btn.Cursor = Cursors.Hand;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.LightGray;

                try
                {
                    if (!string.IsNullOrWhiteSpace(item.HinhAnh) && File.Exists(item.HinhAnh))
                    {
                        Image img = Image.FromFile(item.HinhAnh);
                        btn.Image = new Bitmap(img, new Size(80, 80));
                    }
                }
                catch { }

                btn.Click += (s, e) =>
                {
                    monDangChon = item;
                    foreach (Control ctrl in flpMonAn.Controls) ctrl.BackColor = Color.White;
                    btn.BackColor = Color.Cyan;
                };

                flpMonAn.Controls.Add(btn);
            }
        }

        private void BtnXoaMon_Click(object sender, EventArgs e)
        {
            if (banDangChon == null) return;
            if (lsvBill.SelectedItems.Count == 0) return;
            if (isPhaCheMode)
            {
                MessageBox.Show("Pha chế không được phép xóa món!", "Cảnh báo");
                return;
            }

            int maHD = BanHangBUS.Instance.GetUnpaidBillIDByTable(banDangChon.MaBan);
            if (maHD == -1) return;

            if (MessageBox.Show("Bạn muốn xóa món này khỏi hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                foreach (ListViewItem item in lsvBill.SelectedItems)
                {
                    string tenMon = item.Text;
                    int slHienTai = int.Parse(item.SubItems[1].Text);
                    decimal donGia = decimal.Parse(item.SubItems[2].Text.Replace(",", "").Replace(".", ""));

                    int maMon = -1;
                    foreach (LoaiMonAn loai in BanHangBUS.Instance.GetListLoaiMonAn())
                    {
                        foreach (MonAn mon in BanHangBUS.Instance.GetListMonAnByLoai(loai.MaLoai))
                            if (mon.TenMon == tenMon) { maMon = mon.MaMon; break; }
                        if (maMon != -1) break;
                    }

                    if (maMon != -1) BanHangBUS.Instance.InsertBillInfo(maHD, maMon, -slHienTai, donGia);
                }

                ShowBill(banDangChon.MaBan);
                if (lsvBill.Items.Count == 0)
                {
                    BanHangBUS.Instance.UpdateTrangThaiBan(banDangChon.MaBan, "Trong");
                    LoadDanhSachBan();
                    lblTongTien.Text = "Tổng: 0 đ";
                }
            }
        }
    }
}