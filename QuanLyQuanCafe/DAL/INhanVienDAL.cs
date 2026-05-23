using System;
using System.Data;

namespace QuanLyQuanCafe.DAL
{
    public interface INhanVienDAL
    {
        DataTable GetListNhanVien();
        bool InsertNhanVien(string tenNV, string taiKhoan, string matKhau, string quyen, string boPhan, DateTime ngaySinh, string sdt);
        bool UpdateNhanVien(int maNV, string tenNV, string taiKhoan, string matKhau, string quyen, string boPhan, DateTime ngaySinh, string sdt);
        bool DeleteNhanVien(int maNV);
    }
}
