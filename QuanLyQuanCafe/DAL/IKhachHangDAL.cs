using System;
using System.Data;

namespace QuanLyQuanCafe.DAL
{
    public interface IKhachHangDAL
    {
        DataTable GetListKhachHang();
        bool InsertKhachHang(string ten, string user, string pass, string sdt);
        bool UpdateKhachHang(int id, string ten, string user, string pass, string sdt, int diem);
        bool DeleteKhachHang(int id);
    }
}
