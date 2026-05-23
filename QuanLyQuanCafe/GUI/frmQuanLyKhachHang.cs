using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCafe.BUS;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.GUI
{
    public partial class frmQuanLyKhachHang : Form
    {
        // Khai báo biến lưu người dùng
        private readonly TaiKhoanModel currentUser;

        // Truyền user vào (mặc định null để chống lỗi)
        public frmQuanLyKhachHang(TaiKhoanModel user = null)
        {
            InitializeComponent();
            currentUser = user;

            // Đăng ký sự kiện
            this.Load += FrmQuanLyKhachHang_Load;
            dgvKhachHang.CellClick += DgvKhachHang_CellClick;
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => LoadData();
        }

        private void FrmQuanLyKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
            PhanQuyen(); // Gọi hàm phân quyền khi form vừa load
        }

        private void PhanQuyen()
        {
            // Nếu là Nhân viên -> CHỈ ẨN NÚT XÓA, MỞ KHÓA Ô ĐIỂM TÍCH LŨY
            if (currentUser != null && currentUser.VaiTro == "NhanVien")
            {
                btnXoa.Visible = false; // Ẩn tàng hình nút Xóa

                // Kéo nút Làm Mới sang vị trí của nút Xóa cho giao diện cân đối
                btnLamMoi.Location = btnXoa.Location;

                // Đã bỏ khóa ô txtDiem, Nhân viên giờ có thể sửa điểm bình thường!
            }
        }

        private void LoadData()
        {
            // Lấy dữ liệu từ Database
            dgvKhachHang.DataSource = KhachHangBUS.Instance.GetListKhachHang();

            // CHỐNG LẤN Ô, CẮT CHỮ: Căn chỉnh lại kích thước từng cột cho đẹp
            if (dgvKhachHang.Columns.Count > 0)
            {
                dgvKhachHang.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                dgvKhachHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

                dgvKhachHang.Columns["Mã KH"].Width = 70;
                dgvKhachHang.Columns["Tên Khách Hàng"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvKhachHang.Columns["Tài Khoản"].Width = 120;
                dgvKhachHang.Columns["Mật Khẩu"].Width = 120;
                dgvKhachHang.Columns["Số Điện Thoại"].Width = 140;

                dgvKhachHang.Columns["Điểm"].Width = 80;
                dgvKhachHang.Columns["Điểm"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            ClearInputs();
        }

        private void ClearInputs()
        {
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtUser.Clear();
            txtPass.Clear();
            txtSDT.Clear();
            txtDiem.Text = "0";
            txtTenKH.Focus();
        }

        private void DgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra click hợp lệ (không click vào Header)
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                txtMaKH.Text = row.Cells["Mã KH"].Value.ToString();
                txtTenKH.Text = row.Cells["Tên Khách Hàng"].Value.ToString();
                txtUser.Text = row.Cells["Tài Khoản"].Value.ToString();
                txtPass.Text = row.Cells["Mật Khẩu"].Value.ToString();
                txtSDT.Text = row.Cells["Số Điện Thoại"].Value.ToString();
                txtDiem.Text = row.Cells["Điểm"].Value.ToString();
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (KhachHangBUS.Instance.ThemKH(txtTenKH.Text, txtUser.Text, txtPass.Text, txtSDT.Text))
            {
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Tài khoản đã tồn tại hoặc để trống tên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtMaKH.Text);

            // Xử lý an toàn nếu người dùng nhập linh tinh vào ô Điểm
            int diem = 0;
            int.TryParse(txtDiem.Text, out diem);

            if (KhachHangBUS.Instance.SuaKH(id, txtTenKH.Text, txtUser.Text, txtPass.Text, txtSDT.Text, diem))
            {
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = int.Parse(txtMaKH.Text);

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (KhachHangBUS.Instance.XoaKH(id))
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
            }
        }
    }
}