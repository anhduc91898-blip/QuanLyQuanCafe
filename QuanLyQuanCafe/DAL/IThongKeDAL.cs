using System;
using System.Data;

namespace QuanLyQuanCafe.DAL
{
    public interface IThongKeDAL
    {
        DataTable GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay);
        DataTable GetTopMonBanChay(DateTime tuNgay, DateTime denNgay);
        DataTable GetTongQuan(DateTime tuNgay, DateTime denNgay);
    }
}
