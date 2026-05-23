using System;
using System.Data;

namespace QuanLyQuanCafe.DAL
{
    public interface IKhuyenMaiDAL
    {
        DataTable GetListKhuyenMai();
        bool InsertKhuyenMai(string tenKM, int phanTram, DateTime ngayBatDau, DateTime ngayKetThuc);
        bool UpdateKhuyenMai(int maKM, string tenKM, int phanTram, DateTime ngayBatDau, DateTime ngayKetThuc);
        bool DeleteKhuyenMai(int maKM);
    }
}
