using System;
using System.Data;
using System.Windows.Forms;
using QuanLyQuanCafe.BUS;

namespace QuanLyQuanCafe.GUI
{
    public partial class frmQuanLyNhanVien : Form
    {
        public frmQuanLyNhanVien()
        {
            InitializeComponent();
            // Khởi tạo ComboBox Bộ phận
            cbBoPhan.Items.AddRange(new string[] { "Quản Lý", "Pha Chế", "Phục Vụ", "Thu Ngân" });
            cbBoPhan.SelectedIndex = 1; // Mặc định Pha Chế
            cbQuyen.SelectedIndex = 0;
            this.Load += (s, e) => LoadData();
            dgvNhanVien.CellClick += DgvNhanVien_CellClick;
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => LoadData();
        }

        private void LoadData()
        {
            dgvNhanVien.DataSource = NhanVienBUS.Instance.GetListNhanVien();
            if (dgvNhanVien.Columns.Count > 0)
            {
                dgvNhanVien.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
                dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // DÙNG INDEX (0, 1, 2...) ĐỂ TRÁNH LỖI SAI TÊN CỘT DẪN ĐẾN BỊ CHE KHUẤT
                dgvNhanVien.Columns[0].FillWeight = 8;  // Cột 0: Mã NV
                dgvNhanVien.Columns[1].FillWeight = 25; // Cột 1: Tên Nhân Viên (Đã tăng tỷ lệ để không bị co rúm)
                dgvNhanVien.Columns[2].FillWeight = 12; // Cột 2: Tài Khoản
                dgvNhanVien.Columns[3].FillWeight = 12; // Cột 3: Mật Khẩu
                dgvNhanVien.Columns[4].FillWeight = 10; // Cột 4: Quyền
                dgvNhanVien.Columns[5].FillWeight = 11; // Cột 5: Bộ Phận
                dgvNhanVien.Columns[6].FillWeight = 10; // Cột 6: Ngày Sinh
                dgvNhanVien.Columns[7].FillWeight = 12; // Cột 7: Số Điện Thoại

                // Căn giữa một số cột
                dgvNhanVien.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvNhanVien.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvNhanVien.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvNhanVien.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvNhanVien.Columns[6].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtMaNV.Clear();
            txtTenNV.Clear();
            txtTaiKhoan.Clear();
            txtMatKhau.Clear();
            cbQuyen.SelectedIndex = 0;
            cbBoPhan.SelectedIndex = 1;   // Pha Chế mặc định
            dtpNgaySinh.Value = DateTime.Now;
            txtSDT.Clear();
            txtTenNV.Focus();
        }

        private void DgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];

                // CẬP NHẬT: Dùng Index để tránh lỗi click vào hàng bị văng app nếu sai tên cột
                txtMaNV.Text = row.Cells[0].Value?.ToString();
                txtTenNV.Text = row.Cells[1].Value?.ToString();
                txtTaiKhoan.Text = row.Cells[2].Value?.ToString();
                txtMatKhau.Text = row.Cells[3].Value?.ToString();
                cbQuyen.Text = row.Cells[4].Value?.ToString();
                cbBoPhan.Text = row.Cells[5].Value?.ToString();
                if (DateTime.TryParse(row.Cells[6].Value?.ToString(), out DateTime ngay))
                    dtpNgaySinh.Value = ngay;
                txtSDT.Text = row.Cells[7].Value?.ToString();
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (NhanVienBUS.Instance.ThemNV(txtTenNV.Text, txtTaiKhoan.Text, txtMatKhau.Text,
                cbQuyen.Text, cbBoPhan.Text, dtpNgaySinh.Value, txtSDT.Text))
            {
                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Tài khoản đã tồn tại hoặc bạn nhập thiếu thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int maNV = int.Parse(txtMaNV.Text);
            if (NhanVienBUS.Instance.SuaNV(maNV, txtTenNV.Text, txtTaiKhoan.Text, txtMatKhau.Text,
                cbQuyen.Text, cbBoPhan.Text, dtpNgaySinh.Value, txtSDT.Text))
            {
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Tên tài khoản mới đã bị trùng hoặc bạn nhập thiếu thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int maNV = int.Parse(txtMaNV.Text);
            if (cbQuyen.Text == "Admin" && txtMaNV.Text == "1")
            {
                MessageBox.Show("Bạn không thể xóa tài khoản Quản trị viên tối cao!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn vô hiệu hóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (NhanVienBUS.Instance.XoaNV(maNV))
                {
                    MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
            }
        }
    }
}