using System;
using System.Data;

namespace QuanLyQuanCafe.DAL
{
    public class NhanVienDAL : INhanVienDAL
    {
        private static NhanVienDAL instance;
        public static NhanVienDAL Instance
        {
            get { if (instance == null) instance = new NhanVienDAL(); return instance; }
            private set { instance = value; }
        }

        private NhanVienDAL() { }

        public DataTable GetListNhanVien()
        {
            string query = @"SELECT MaNV AS [Mã NV], TenNV AS [Tên Nhân Viên], 
                                    TaiKhoan AS [Tài Khoản], MatKhau AS [Mật Khẩu], 
                                    Quyen AS [Quyền], BoPhan AS [Bộ Phận], 
                                    NgaySinh AS [Ngày Sinh], SDT AS [Số Điện Thoại] 
                             FROM NhanVien WHERE TrangThai = 1";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public bool InsertNhanVien(string tenNV, string taiKhoan, string matKhau, string quyen, string boPhan, DateTime ngaySinh, string sdt)
        {
            string checkQuery = $"SELECT * FROM NhanVien WHERE TaiKhoan = '{taiKhoan}'";
            if (DataProvider.Instance.ExecuteQuery(checkQuery).Rows.Count > 0) return false;

            string query = $"INSERT INTO NhanVien (TenNV, TaiKhoan, MatKhau, Quyen, BoPhan, NgaySinh, SDT, TrangThai) " +
                           $"VALUES (N'{tenNV}', '{taiKhoan}', '{matKhau}', '{quyen}', N'{boPhan}', '{ngaySinh:yyyy-MM-dd}', '{sdt}', 1)";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }

        public bool UpdateNhanVien(int maNV, string tenNV, string taiKhoan, string matKhau, string quyen, string boPhan, DateTime ngaySinh, string sdt)
        {
            string checkQuery = $"SELECT * FROM NhanVien WHERE TaiKhoan = '{taiKhoan}' AND MaNV != {maNV}";
            if (DataProvider.Instance.ExecuteQuery(checkQuery).Rows.Count > 0) return false;

            string query = $"UPDATE NhanVien SET TenNV = N'{tenNV}', TaiKhoan = '{taiKhoan}', MatKhau = '{matKhau}', " +
                           $"Quyen = '{quyen}', BoPhan = N'{boPhan}', NgaySinh = '{ngaySinh:yyyy-MM-dd}', SDT = '{sdt}' " +
                           $"WHERE MaNV = {maNV}";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }

        public bool DeleteNhanVien(int maNV)
        {
            string query = $"UPDATE NhanVien SET TrangThai = 0 WHERE MaNV = {maNV}";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }
    }
}