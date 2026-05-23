using System.Data;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.DAL
{
    public class TaiKhoanDAL : ITaiKhoanDAL
    {
        private static TaiKhoanDAL instance;
        public static TaiKhoanDAL Instance
        {
            get { if (instance == null) instance = new TaiKhoanDAL(); return instance; }
            private set { instance = value; }
        }

        public TaiKhoanModel Login(string username, string password)
        {
            // 1. Kiểm tra trong bảng Nhân Viên (Admin / NhanVien)
            string queryNV = "SELECT * FROM NhanVien WHERE TaiKhoan = @user AND MatKhau = @pass AND TrangThai = 1";
            DataTable dtNV = DataProvider.Instance.ExecuteQuery(queryNV, new object[] { username, password });

            if (dtNV.Rows.Count > 0)
            {
                DataRow row = dtNV.Rows[0];
                return new TaiKhoanModel
                {
                    Id = (int)row["MaNV"],
                    TenHienThi = row["TenNV"].ToString(),
                    Username = row["TaiKhoan"].ToString(),
                    VaiTro = row["Quyen"].ToString(),
                    BoPhan = row["BoPhan"].ToString()     
                };
            }

            // 2. Nếu không phải Nhân viên, kiểm tra tiếp bảng Khách Hàng
            string queryKH = "SELECT * FROM KhachHang WHERE TaiKhoan = @user AND MatKhau = @pass AND TrangThai = 1";
            DataTable dtKH = DataProvider.Instance.ExecuteQuery(queryKH, new object[] { username, password });

            if (dtKH.Rows.Count > 0)
            {
                DataRow row = dtKH.Rows[0];
                return new TaiKhoanModel
                {
                    Id = (int)row["MaKH"],
                    TenHienThi = row["TenKH"].ToString(),
                    Username = row["TaiKhoan"].ToString(),
                    VaiTro = "KhachHang",
                    BoPhan = ""     // Khách hàng không có bộ phận
                };
            }

            return null;
        }
    }
}