using System;
using System.Data;

namespace QuanLyQuanCafe.DAL
{
    public class ThongKeDAL : IThongKeDAL
    {
        private static ThongKeDAL instance;
        public static ThongKeDAL Instance
        {
            get { if (instance == null) instance = new ThongKeDAL(); return instance; }
            private set { instance = value; }
        }

        private ThongKeDAL() { }

        // 1. Thống kê Doanh Thu theo từng ngày trong khoảng thời gian
        public DataTable GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string query = $@"
                SELECT CAST(NgayLap AS DATE) AS Ngay, 
                       SUM(ThanhToan) AS DoanhThu 
                FROM HoaDon 
                WHERE TrangThai = 1 
                  AND CAST(NgayLap AS DATE) >= '{tuNgay:yyyy-MM-dd}' 
                  AND CAST(NgayLap AS DATE) <= '{denNgay:yyyy-MM-dd}' 
                GROUP BY CAST(NgayLap AS DATE) 
                ORDER BY Ngay ASC";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        // 2. Lấy Top 5 món ăn bán chạy nhất
        public DataTable GetTopMonBanChay(DateTime tuNgay, DateTime denNgay)
        {
            string query = $@"
                SELECT TOP 5 m.TenMon, SUM(ct.SoLuong) AS TongSoLuong
                FROM ChiTietHoaDon ct
                JOIN MonAn m ON ct.MaMon = m.MaMon
                JOIN HoaDon h ON ct.MaHD = h.MaHD
                WHERE h.TrangThai = 1 
                  AND CAST(h.NgayLap AS DATE) >= '{tuNgay:yyyy-MM-dd}' 
                  AND CAST(h.NgayLap AS DATE) <= '{denNgay:yyyy-MM-dd}'
                GROUP BY m.TenMon
                ORDER BY TongSoLuong DESC";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        // 3. Lấy thông số Tổng quan (Tổng số đơn, Tổng doanh thu)
        public DataTable GetTongQuan(DateTime tuNgay, DateTime denNgay)
        {
            string query = $@"
                SELECT COUNT(MaHD) AS TongDon, ISNULL(SUM(ThanhToan), 0) AS TongDoanhThu
                FROM HoaDon
                WHERE TrangThai = 1
                  AND CAST(NgayLap AS DATE) >= '{tuNgay:yyyy-MM-dd}' 
                  AND CAST(NgayLap AS DATE) <= '{denNgay:yyyy-MM-dd}'";
            return DataProvider.Instance.ExecuteQuery(query);
        }
    }
}