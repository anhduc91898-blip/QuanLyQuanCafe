using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using QuanLyQuanCafe.BUS;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.GUI
{
    public partial class frmLogin : Form
    {
        // Khai báo thư viện Win32 để hỗ trợ kéo thả Form không viền
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        public frmLogin()
        {
            InitializeComponent();
        }

        // ================= HIỆU ỨNG VẼ GIAO DIỆN VÀ LOGO =================
        private void PnlLeft_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 1. Vẽ nền Gradient từ Tím sang Xanh
            using (LinearGradientBrush brush = new LinearGradientBrush(pnlLeft.ClientRectangle, Color.FromArgb(108, 92, 231), Color.FromArgb(0, 206, 201), 45F))
            {
                g.FillRectangle(brush, pnlLeft.ClientRectangle);
            }

            // 2. Vẽ Logo Vector Hình Tách Cafe
            int logoSize = 120;
            int rectX = (pnlLeft.Width - logoSize) / 2;
            int rectY = 70;

            Color logoColor = Color.FromArgb(255, 234, 167);
            Color steamColor = Color.FromArgb(200, Color.White);

            using (Pen logoPen = new Pen(logoColor, 7))
            using (SolidBrush steamBrush = new SolidBrush(steamColor))
            {
                logoPen.StartCap = LineCap.Round;
                logoPen.EndCap = LineCap.Round;

                // Thân và Quai tách
                g.DrawArc(logoPen, rectX + 20, rectY + 40, 80, 60, 0, 180);
                g.DrawLine(logoPen, rectX + 20, rectY + 70, rectX + 100, rectY + 70);
                g.DrawArc(logoPen, rectX + 90, rectY + 50, 25, 35, -90, 180);

                // Khói bốc lên
                g.FillEllipse(steamBrush, rectX + 40, rectY + 15, 12, 30);
                g.FillEllipse(steamBrush, rectX + 60, rectY + 5, 15, 35);
                g.FillEllipse(steamBrush, rectX + 80, rectY + 20, 12, 25);
            }
        }

        // Hỗ trợ kéo thả Form khi click giữ chuột trái vào Panel hoặc Logo
        private void DragForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void TxtUsername_Enter(object sender, EventArgs e)
        {
            pnlLineUser.BackColor = Color.FromArgb(108, 92, 231);
            lblUser.ForeColor = Color.FromArgb(108, 92, 231);
        }

        private void TxtUsername_Leave(object sender, EventArgs e)
        {
            pnlLineUser.BackColor = Color.LightGray;
            lblUser.ForeColor = Color.Gray;
        }

        private void TxtPassword_Enter(object sender, EventArgs e)
        {
            pnlLinePass.BackColor = Color.FromArgb(108, 92, 231);
            lblPass.ForeColor = Color.FromArgb(108, 92, 231);
        }

        private void TxtPassword_Leave(object sender, EventArgs e)
        {
            pnlLinePass.BackColor = Color.LightGray;
            lblPass.ForeColor = Color.Gray;
        }

        private void BtnLogin_MouseEnter(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(162, 155, 254);
        }

        private void BtnLogin_MouseLeave(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.FromArgb(108, 92, 231);
        }

        private void BtnExit_MouseEnter(object sender, EventArgs e)
        {
            btnExit.BackColor = Color.FromArgb(223, 230, 233);
            btnExit.ForeColor = Color.FromArgb(45, 52, 54);
        }

        private void BtnExit_MouseLeave(object sender, EventArgs e)
        {
            btnExit.BackColor = Color.FromArgb(178, 190, 195);
            btnExit.ForeColor = Color.White;
        }

        // ================= XỬ LÝ LOGIC ĐĂNG NHẬP =================
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text;
            string pass = txtPassword.Text;

            // Sử dụng TaiKhoanBUS để kiểm tra cả Admin, NhanVien và KhachHang
            TaiKhoanModel tk = TaiKhoanBUS.Instance.Login(user, pass);

            if (tk != null)
            {
                this.Hide();
                frmMain fMain = new frmMain(tk);
                fMain.Show();
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu! Vui lòng kiểm tra lại.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Thoát phần mềm
        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}