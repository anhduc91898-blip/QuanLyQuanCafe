using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyQuanCafe.BUS;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.GUI
{
    public partial class frmQuanLyBan : Form
    {
        // Khai báo biến lưu người dùng
        private readonly TaiKhoanModel currentUser;

        // Truyền user vào (mặc định null để chống lỗi)
        public frmQuanLyBan(TaiKhoanModel user = null)
        {
            InitializeComponent();
            currentUser = user;

            // TỰ ĐỘNG NẠP LẠI COMBOBOX THÀNH TIẾNG VIỆT CÓ DẤU
            cbTrangThai.Items.Clear();
            cbTrangThai.Items.AddRange(new string[] { "Trống", "Đang sử dụng", "Đã đặt" });
            cbTrangThai.SelectedIndex = 0;

            this.Load += FrmQuanLyBan_Load;
            dgvBan.CellClick += DgvBan_CellClick;

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
        }

        private void FrmQuanLyBan_Load(object sender, EventArgs e)
        {
            LoadData();
            PhanQuyen(); // Gọi hàm phân quyền khi form vừa load lên
        }

        private void PhanQuyen()
        {
            // Nếu là Nhân viên -> ẨN LUÔN nút Thêm, Xóa
            if (currentUser != null && currentUser.VaiTro == "NhanVien")
            {
                btnThem.Visible = false;
                btnXoa.Visible = false;

                // ==============================================================
                // FIX LỖI GIAO DIỆN (DO ZOOM DPI MÀN HÌNH WINDOWS)
                // Tuyệt đối không dùng số cứng (320), lấy tọa độ động đã scale!
                // ==============================================================

                // Kéo nút Sửa vào đúng vị trí của nút Thêm
                btnSua.Location = btnThem.Location;

                // Đẩy nút Làm Mới nằm cạnh nút Sửa (cách nhau 20 pixel)
                btnLamMoi.Location = new Point(btnSua.Right + 20, btnSua.Top);

                // Khóa ô đổi Tên Bàn (Chỉ cho phép đổi Trạng thái)
                txtTenBan.ReadOnly = true;
                txtTenBan.BackColor = Color.WhiteSmoke;
            }
        }

        private void LoadData()
        {
            dgvBan.DataSource = BanBUS.Instance.GetAllBan();
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtMaBan.Clear();
            txtTenBan.Clear();
            cbTrangThai.SelectedIndex = 0; // Mặc định là 'Trống'
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void DgvBan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBan.Rows[e.RowIndex];
                txtMaBan.Text = row.Cells["Mã Bàn"].Value.ToString();
                txtTenBan.Text = row.Cells["Tên Bàn"].Value.ToString();
                cbTrangThai.Text = row.Cells["Trạng Thái"].Value.ToString();
            }
        }

        // HÀM DỊCH TỪ TIẾNG VIỆT (GIAO DIỆN) SANG MÃ CỦA DATABASE
        private string ChuyenTrangThaiDB(string trangThaiVN)
        {
            if (trangThaiVN == "Trống") return "Trong";
            if (trangThaiVN == "Đang sử dụng") return "DangSuDung";
            if (trangThaiVN == "Đã đặt") return "DaDat";
            return "Trong";
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string tenBan = txtTenBan.Text.Trim();
            string trangThaiDB = ChuyenTrangThaiDB(cbTrangThai.Text);

            if (string.IsNullOrEmpty(tenBan))
            {
                MessageBox.Show("Vui lòng nhập tên bàn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (BanBUS.Instance.ThemBan(tenBan, trangThaiDB))
            {
                MessageBox.Show("Thêm bàn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Tên bàn đã tồn tại trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaBan.Text))
            {
                MessageBox.Show("Vui lòng chọn một bàn trong danh sách bên phải để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maBan = int.Parse(txtMaBan.Text);
            string tenBan = txtTenBan.Text.Trim();
            string trangThaiDB = ChuyenTrangThaiDB(cbTrangThai.Text);

            if (string.IsNullOrEmpty(tenBan))
            {
                MessageBox.Show("Tên bàn không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (BanBUS.Instance.SuaBan(maBan, tenBan, trangThaiDB))
            {
                MessageBox.Show("Cập nhật thông tin bàn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaBan.Text))
            {
                MessageBox.Show("Vui lòng chọn một bàn trong danh sách bên phải để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maBan = int.Parse(txtMaBan.Text);

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa bàn này khỏi hệ thống?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (BanBUS.Instance.XoaBan(maBan))
                {
                    MessageBox.Show("Xóa bàn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Không thể xóa bàn đang có khách (Trạng thái: Đang sử dụng)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}