using System;
using System.Data;

namespace QuanLyQuanCafe.DAL
{
    public interface IThucDonDAL
    {
        DataTable GetListMonAn();
        DataTable GetListLoaiMonAn();
        bool InsertMonAn(string tenMon, int maLoai, decimal gia, string hinhAnh);
        bool UpdateMonAn(int maMon, string tenMon, int maLoai, decimal gia, string hinhAnh);
        bool DeleteMonAn(int maMon);
    }
}
