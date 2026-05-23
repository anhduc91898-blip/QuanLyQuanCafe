using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCafe.BUS;
using QuanLyQuanCafe.Models; // Thêm thư viện để nhận diện user

namespace QuanLyQuanCafe.GUI
{
    public partial class frmQuanLyKhuyenMai : Form
    {
        // Khai báo biến lưu người dùng đang đăng nhập
        private readonly TaiKhoanModel currentUser;

        // Truyền user vào (mặc định null để chống lỗi)
        public frmQuanLyKhuyenMai(TaiKhoanModel user = null)
        {
            InitializeComponent();
            currentUser = user;

            this.Load += FrmQuanLyKhuyenMai_Load;
            dgvKhuyenMai.CellClick += DgvKhuyenMai_CellClick;
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => LoadData();
        }

        private void FrmQuanLyKhuyenMai_Load(object sender, EventArgs e)
        {
            LoadData();
            PhanQuyen(); // Gọi phân quyền ngay khi load form
        }

        private void PhanQuyen()
        {
            // Nếu không phải là Admin (Tức là Nhân Viên hoặc Khách Hàng) -> CHỈ CHO XEM
            if (currentUser != null && currentUser.VaiTro != "Admin")
            {
                // Ẩn tàng hình các nút thao tác dữ liệu
                btnThem.Visible = false;
                btnSua.Visible = false;
                btnXoa.Visible = false;

                // Kéo nút Làm Mới qua trái thế chỗ nút Thêm cho đẹp đội hình
                btnLamMoi.Location = btnThem.Location;

                // Khóa các ô nhập liệu, bôi nền xám cho trực quan
                txtTenKM.ReadOnly = true;
                txtTenKM.BackColor = Color.WhiteSmoke;

                nmrPhanTram.Enabled = false;
                nmrPhanTram.BackColor = Color.WhiteSmoke;

                dtpNgayBatDau.Enabled = false;
                dtpNgayKetThuc.Enabled = false;
            }
        }

        private void LoadData()
        {
            dgvKhuyenMai.DataSource = KhuyenMaiBUS.Instance.GetListKhuyenMai();

            // CHỐNG LẤN Ô, CHIA TỶ LỆ CHUẨN XÁC
            if (dgvKhuyenMai.Columns.Count > 0)
            {
                dgvKhuyenMai.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                dgvKhuyenMai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                dgvKhuyenMai.Columns["Mã KM"].Width = 80;
                dgvKhuyenMai.Columns["Mã KM"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dgvKhuyenMai.Columns["Tên Khuyến Mãi"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

                dgvKhuyenMai.Columns["Giảm Giá (%)"].Width = 120;
                dgvKhuyenMai.Columns["Giảm Giá (%)"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvKhuyenMai.Columns["Giảm Giá (%)"].DefaultCellStyle.ForeColor = Color.Red;
                dgvKhuyenMai.Columns["Giảm Giá (%)"].DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

                dgvKhuyenMai.Columns["Ngày Bắt Đầu"].Width = 140;
                dgvKhuyenMai.Columns["Ngày Bắt Đầu"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvKhuyenMai.Columns["Ngày Bắt Đầu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                dgvKhuyenMai.Columns["Ngày Kết Thúc"].Width = 140;
                dgvKhuyenMai.Columns["Ngày Kết Thúc"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvKhuyenMai.Columns["Ngày Kết Thúc"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            ClearInputs();
        }

        private void ClearInputs()
        {
            txtMaKM.Clear();
            txtTenKM.Clear();
            nmrPhanTram.Value = 0;
            dtpNgayBatDau.Value = DateTime.Now;
            dtpNgayKetThuc.Value = DateTime.Now.AddMonths(1);
            txtTenKM.Focus();
        }

        private void DgvKhuyenMai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhuyenMai.Rows[e.RowIndex];
                txtMaKM.Text = row.Cells["Mã KM"].Value.ToString();
                txtTenKM.Text = row.Cells["Tên Khuyến Mãi"].Value.ToString();

                int phanTram;
                if (int.TryParse(row.Cells["Giảm Giá (%)"].Value.ToString(), out phanTram))
                    nmrPhanTram.Value = phanTram;

                DateTime tuNgay, denNgay;
                if (DateTime.TryParse(row.Cells["Ngày Bắt Đầu"].Value.ToString(), out tuNgay))
                    dtpNgayBatDau.Value = tuNgay;

                if (DateTime.TryParse(row.Cells["Ngày Kết Thúc"].Value.ToString(), out denNgay))
                    dtpNgayKetThuc.Value = denNgay;
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (dtpNgayBatDau.Value.Date > dtpNgayKetThuc.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (KhuyenMaiBUS.Instance.ThemKM(txtTenKM.Text, (int)nmrPhanTram.Value, dtpNgayBatDau.Value, dtpNgayKetThuc.Value))
            {
                MessageBox.Show("Thêm khuyến mãi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Vui lòng nhập tên chương trình khuyến mãi!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKM.Text))
            {
                MessageBox.Show("Vui lòng chọn khuyến mãi cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpNgayBatDau.Value.Date > dtpNgayKetThuc.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maKM = int.Parse(txtMaKM.Text);

            if (KhuyenMaiBUS.Instance.SuaKM(maKM, txtTenKM.Text, (int)nmrPhanTram.Value, dtpNgayBatDau.Value, dtpNgayKetThuc.Value))
            {
                MessageBox.Show("Cập nhật khuyến mãi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKM.Text))
            {
                MessageBox.Show("Vui lòng chọn khuyến mãi cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maKM = int.Parse(txtMaKM.Text);

            if (MessageBox.Show("Bạn có chắc chắn muốn kết thúc (xóa) chương trình khuyến mãi này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (KhuyenMaiBUS.Instance.XoaKM(maKM))
                {
                    MessageBox.Show("Xóa khuyến mãi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
            }
        }
    }
}