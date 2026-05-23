using System;
using System.Data;

namespace QuanLyQuanCafe.DAL
{
    public interface IHoaDonDAL
    {
        DataTable GetListHoaDonByDate(DateTime tuNgay, DateTime denNgay);
        DataTable GetChiTietHoaDon(int maHD);
    }
}
