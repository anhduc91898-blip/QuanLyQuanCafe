using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QuanLyQuanCafe.BUS;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.GUI
{
    public partial class frmQuanLyThucDon : Form
    {
        private readonly TaiKhoanModel currentUser;

        public frmQuanLyThucDon(TaiKhoanModel user = null)
        {
            InitializeComponent();
            currentUser = user;

            this.Load += FrmQuanLyThucDon_Load;
            dgvThucDon.CellClick += DgvThucDon_CellClick;
            btnChonAnh.Click += BtnChonAnh_Click;

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
        }

        private void FrmQuanLyThucDon_Load(object sender, EventArgs e)
        {
            LoadComboBoxLoaiMon();
            LoadData();
            PhanQuyen();
        }

        private void PhanQuyen()
        {
            if (currentUser != null && currentUser.VaiTro != "Admin")
            {
                btnThem.Visible = false;
                btnSua.Visible = false;
                btnXoa.Visible = false;
                btnChonAnh.Visible = false;

                btnLamMoi.Location = btnThem.Location;

                txtTenMon.ReadOnly = true;
                txtHinhAnh.ReadOnly = true;
                cbLoaiMon.Enabled = false;
                nmrGia.Enabled = false;

                txtTenMon.BackColor = Color.WhiteSmoke;
                txtHinhAnh.BackColor = Color.WhiteSmoke;
            }
        }

        private void LoadComboBoxLoaiMon()
        {
            DataTable dtLoai = ThucDonBUS.Instance.GetListLoaiMonAn();
            cbLoaiMon.DataSource = dtLoai;
            cbLoaiMon.DisplayMember = "TenLoai";
            cbLoaiMon.ValueMember = "MaLoai";
        }

        private void LoadData()
        {
            dgvThucDon.DataSource = ThucDonBUS.Instance.GetListMonAn();

            if (dgvThucDon.Columns["Đơn Giá"] != null)
            {
                dgvThucDon.Columns["Đơn Giá"].DefaultCellStyle.Format = "N0";
            }
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtMaMon.Clear();
            txtTenMon.Clear();
            if (cbLoaiMon.Items.Count > 0) cbLoaiMon.SelectedIndex = 0;
            nmrGia.Value = 0;
            txtHinhAnh.Clear();
            picHinhAnh.Image = null;
            txtTenMon.Focus();
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void DgvThucDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvThucDon.Rows[e.RowIndex];
                txtMaMon.Text = row.Cells["Mã Món"].Value.ToString();
                txtTenMon.Text = row.Cells["Tên Món"].Value.ToString();
                cbLoaiMon.Text = row.Cells["Loại Món"].Value.ToString();

                decimal gia;
                if (decimal.TryParse(row.Cells["Đơn Giá"].Value.ToString(), out gia))
                    nmrGia.Value = gia;

                string path = row.Cells["Hình Ảnh"].Value.ToString();
                txtHinhAnh.Text = path;

                LoadImageToPictureBox(path);
            }
        }

        private void LoadImageToPictureBox(string path)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
                {
                    using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                    {
                        picHinhAnh.Image = Image.FromStream(fs);
                    }
                }
                else
                {
                    picHinhAnh.Image = null;
                }
            }
            catch
            {
                picHinhAnh.Image = null;
            }
        }

        private void BtnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn hình ảnh món ăn";
                ofd.Filter = "Image Files(*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtHinhAnh.Text = ofd.FileName;
                    LoadImageToPictureBox(ofd.FileName);
                }
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string tenMon = txtTenMon.Text.Trim();
            if (cbLoaiMon.SelectedValue == null) return;
            int maLoai = (int)cbLoaiMon.SelectedValue;
            decimal gia = nmrGia.Value;
            string hinhAnh = txtHinhAnh.Text.Trim();

            if (string.IsNullOrEmpty(tenMon))
            {
                MessageBox.Show("Vui lòng nhập tên món ăn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ThucDonBUS.Instance.InsertMonAn(tenMon, maLoai, gia, hinhAnh))
            {
                MessageBox.Show("Thêm món ăn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaMon.Text))
            {
                MessageBox.Show("Vui lòng chọn một món trong danh sách để sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maMon = int.Parse(txtMaMon.Text);
            string tenMon = txtTenMon.Text.Trim();
            if (cbLoaiMon.SelectedValue == null) return;
            int maLoai = (int)cbLoaiMon.SelectedValue;
            decimal gia = nmrGia.Value;
            string hinhAnh = txtHinhAnh.Text.Trim();

            if (string.IsNullOrEmpty(tenMon))
            {
                MessageBox.Show("Tên món không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ThucDonBUS.Instance.UpdateMonAn(maMon, tenMon, maLoai, gia, hinhAnh))
            {
                MessageBox.Show("Cập nhật món ăn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaMon.Text))
            {
                MessageBox.Show("Vui lòng chọn một món để xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maMon = int.Parse(txtMaMon.Text);

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa món này khỏi thực đơn?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (ThucDonBUS.Instance.DeleteMonAn(maMon))
                {
                    MessageBox.Show("Xóa món ăn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Không thể xóa món ăn này vì đã có dữ liệu trong các Hóa đơn cũ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}