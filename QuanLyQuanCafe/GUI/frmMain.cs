using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.GUI
{
    public partial class frmMain : Form
    {
        #region Fields & Constants
        private readonly TaiKhoanModel currentUser;
        private bool sidebarExpanded = true;
        private readonly int sidebarExpandedWidth = 260;
        private readonly int sidebarCollapsedWidth = 65;
        private Button currentBtn;
        private readonly Panel leftBorderBtn;
        private Form activeForm = null;
        private readonly List<Button> menuOrder = new List<Button>();
        private readonly Color primaryColor = Color.FromArgb(108, 92, 231);
        private readonly Color accentColor = Color.FromArgb(0, 206, 201);
        private readonly Color hoverColor = Color.FromArgb(99, 110, 114);
        #endregion

        #region P/Invoke - Bo góc
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);
        #endregion

        public frmMain(TaiKhoanModel user)
        {
            InitializeComponent();
            currentUser = user;

            menuOrder.AddRange(new[]
            {
                btnBanHang, btnBan, btnThucDon, btnKhachHang,
                btnNhanVien, btnHoaDon, btnKhuyenMai, btnThongKe
            });

            leftBorderBtn = new Panel { Size = new Size(5, 50), BackColor = accentColor };
            pnlSidebar.Controls.Add(leftBorderBtn);

            SetupMenuButtons();
            SetupUI();

            pnlHeader.Resize += (s, e) =>
            {
                if (lblUser.Width > 0)
                {
                    lblUser.Left = pnlHeader.Width - lblUser.Width - 20;
                    lblUser.Top = (pnlHeader.Height - lblUser.Height) / 2;
                }
            };
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            if (currentUser == null) return;
            lblWelcome.Text = "Bảng điều khiển";
            LoadUserText();
            PhanQuyen();
        }

        private void PhanQuyen()
        {
            if (currentUser == null) return;

            foreach (var btn in menuOrder) btn.Visible = false;

            if (currentUser.VaiTro == "Admin" || currentUser.BoPhan == "Quản Lý")
            {
                SetVisibleButtons(true, true, true, true, true, true, true, true);
                btnBanHang.PerformClick();
            }
            else if (currentUser.VaiTro == "NhanVien")
            {
                switch (currentUser.BoPhan)
                {
                    case "Pha Chế":
                        SetVisibleButtons(true, false, false, false, false, false, false, true);
                        btnBanHang.PerformClick();
                        break;

                    case "Phục Vụ":
                        SetVisibleButtons(true, true, true, true, false, false, false, false);
                        btnBanHang.PerformClick();
                        break;

                    case "Thu Ngân":
                        SetVisibleButtons(false, false, false, false, false, true, true, true);
                        btnHoaDon.PerformClick();
                        break;

                    default:
                        SetVisibleButtons(true, false, true, false, false, false, false, false);
                        btnBanHang.PerformClick();
                        break;
                }
            }
            else
            {
                SetVisibleButtons(false, false, true, false, false, false, true, false);
                btnThucDon.PerformClick();
            }

            ReorderMenuItems();
        }

        private void SetVisibleButtons(bool banHang, bool quanLyBan, bool thucDon, bool khachHang,
                                       bool nhanVien, bool hoaDon, bool khuyenMai, bool thongKe)
        {
            btnBanHang.Visible = banHang;
            btnBan.Visible = quanLyBan;
            btnThucDon.Visible = thucDon;
            btnKhachHang.Visible = khachHang;
            btnNhanVien.Visible = nhanVien;
            btnHoaDon.Visible = hoaDon;
            btnKhuyenMai.Visible = khuyenMai;
            btnThongKe.Visible = thongKe;
        }

        private void SetupMenuButtons()
        {
            btnBanHang.Text = " ☕ Bán hàng";
            btnBan.Text = " 🪑 Quản lý Bàn";
            btnThucDon.Text = " 🍔 Thực đơn";
            btnKhachHang.Text = " 👥 Khách hàng";
            btnNhanVien.Text = " 👨‍🍳 Nhân viên";
            btnHoaDon.Text = " 🧾 Hóa đơn";
            btnKhuyenMai.Text = " 🎁 Khuyến mãi";
            btnThongKe.Text = " 📈 Thống kê";

            foreach (Button btn in menuOrder)
            {
                if (btn == null) continue;
                btn.Tag = btn.Text;
                btn.Click += BtnMenu_Click;
                btn.MouseEnter += (s, e) => { if (currentBtn != btn) btn.BackColor = hoverColor; };
                btn.MouseLeave += (s, e) => { if (currentBtn != btn) btn.BackColor = Color.Transparent; };
            }
        }

        private void SetupUI()
        {
            lblUser.AutoSize = false;
            lblUser.Height = 40;
            lblUser.BackColor = primaryColor;
            lblUser.TextAlign = ContentAlignment.MiddleCenter;
            lblUser.Cursor = Cursors.Hand;
            lblUser.Click += lblUser_Click;
            lblUser.MouseEnter += (s, e) => { lblUser.BackColor = Color.FromArgb(214, 48, 49); lblUser.Text = "🚪 Đăng xuất"; };
            lblUser.MouseLeave += (s, e) => { lblUser.BackColor = primaryColor; LoadUserText(); };
        }

        private void LoadUserText()
        {
            if (currentUser == null) return;

            string boPhanDisplay = currentUser.VaiTro == "KhachHang"
                ? "Khách hàng"
                : !string.IsNullOrEmpty(currentUser.BoPhan)
                    ? currentUser.BoPhan
                    : "Nhân viên";

            string fullName = $"👤 {currentUser.TenHienThi} ({boPhanDisplay})";
            lblUser.Text = fullName;

            int textWidth = TextRenderer.MeasureText(fullName, lblUser.Font).Width;
            lblUser.Width = Math.Max(textWidth + 40, 220);
            lblUser.Left = pnlHeader.Width - lblUser.Width - 20;
            lblUser.Top = (pnlHeader.Height - lblUser.Height) / 2;
            lblUser.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, lblUser.Width, lblUser.Height, 20, 20));
        }

        private void ReorderMenuItems()
        {
            int currentY = pnlLogo.Height + 15;
            if (lblDanhMuc.Visible) { lblDanhMuc.Location = new Point(15, currentY); currentY += lblDanhMuc.Height + 15; }

            foreach (Button btn in menuOrder)
            {
                if (btn.Visible) { btn.Location = new Point(0, currentY); currentY += btn.Height; }
            }

            if (currentBtn != null && currentBtn.Visible)
            {
                leftBorderBtn.Location = new Point(0, currentBtn.Location.Y);
                leftBorderBtn.Visible = true;
            }
        }

        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null) activeForm.Close();
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();
        }

        private void BtnMenu_Click(object sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            ActivateButton(btn);

            string title = btn.Text.Trim().Replace("☕", "").Replace("🪑", "").Replace("🍔", "").Replace("👥", "").Replace("👨‍🍳", "").Replace("🧾", "").Replace("🎁", "").Replace("📈", "").Trim();
            lblWelcome.Text = $"Trang chủ / {title}";

            switch (btn.Name)
            {
                case "btnBanHang": OpenChildForm(new frmBanHang(currentUser)); break;
                case "btnBan": OpenChildForm(new frmQuanLyBan(currentUser)); break;
                case "btnThucDon": OpenChildForm(new frmQuanLyThucDon(currentUser)); break;
                case "btnKhachHang": OpenChildForm(new frmQuanLyKhachHang(currentUser)); break;
                case "btnNhanVien": OpenChildForm(new frmQuanLyNhanVien()); break;
                case "btnHoaDon": OpenChildForm(new frmQuanLyHoaDon(currentUser)); break;
                case "btnKhuyenMai": OpenChildForm(new frmQuanLyKhuyenMai(currentUser)); break;
                case "btnThongKe": OpenChildForm(new frmThongKe()); break;
                default: ShowUnderDevelopment(); break;
            }
        }

        private void ActivateButton(Button btn)
        {
            if (currentBtn != null)
            {
                currentBtn.BackColor = Color.Transparent;
                currentBtn.Font = new Font("Segoe UI", 11.2F, FontStyle.Regular);
            }
            currentBtn = btn;
            currentBtn.BackColor = primaryColor;
            currentBtn.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            leftBorderBtn.Location = new Point(0, currentBtn.Location.Y);
            leftBorderBtn.Visible = true;
            leftBorderBtn.BringToFront();
        }

        private void ShowUnderDevelopment()
        {
            if (activeForm != null) activeForm.Close();
            pnlMain.Controls.Clear();
            var lbl = new Label
            {
                Text = "Chức năng đang được phát triển...",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.DarkGray,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlMain.Controls.Add(lbl);
        }

        private void lblUser_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Restart();
                Environment.Exit(0);
            }
        }

        private void btnToggle_Click(object sender, EventArgs e)
        {
            sidebarExpanded = !sidebarExpanded;
            pnlSidebar.Width = sidebarExpanded ? sidebarExpandedWidth : sidebarCollapsedWidth;
            lblDanhMuc.Visible = sidebarExpanded;

            foreach (Button btn in menuOrder)
            {
                if (sidebarExpanded)
                {
                    btn.Text = btn.Tag?.ToString() ?? "";
                    btn.TextAlign = ContentAlignment.MiddleLeft;
                    btn.Padding = new Padding(15, 0, 0, 0);
                }
                else
                {
                    string text = btn.Tag?.ToString() ?? "";
                    btn.Text = text.Contains(" ") ? text.Split(' ')[1] : text;
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.Padding = new Padding(0);
                }
            }
            ReorderMenuItems();
        }
    }
}