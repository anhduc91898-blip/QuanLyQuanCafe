using System;
using System.Data;

namespace QuanLyQuanCafe.DAL
{
    public class KhuyenMaiDAL : IKhuyenMaiDAL
    {
        private static KhuyenMaiDAL instance;
        public static KhuyenMaiDAL Instance
        {
            get { if (instance == null) instance = new KhuyenMaiDAL(); return instance; }
            private set { instance = value; }
        }

        private KhuyenMaiDAL() { }

        public DataTable GetListKhuyenMai()
        {
            string query = @"SELECT MaKM AS [Mã KM], TenKM AS [Tên Khuyến Mãi], 
                                    PhanTram AS [Giảm Giá (%)], 
                                    NgayBatDau AS [Ngày Bắt Đầu], NgayKetThuc AS [Ngày Kết Thúc]
                             FROM KhuyenMai WHERE TrangThai = 1";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public bool InsertKhuyenMai(string tenKM, int phanTram, DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            string query = $"INSERT INTO KhuyenMai (TenKM, PhanTram, NgayBatDau, NgayKetThuc, TrangThai) " +
                           $"VALUES (N'{tenKM}', {phanTram}, '{ngayBatDau:yyyy-MM-dd}', '{ngayKetThuc:yyyy-MM-dd}', 1)";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }

        public bool UpdateKhuyenMai(int maKM, string tenKM, int phanTram, DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            string query = $"UPDATE KhuyenMai SET TenKM = N'{tenKM}', PhanTram = {phanTram}, " +
                           $"NgayBatDau = '{ngayBatDau:yyyy-MM-dd}', NgayKetThuc = '{ngayKetThuc:yyyy-MM-dd}' " +
                           $"WHERE MaKM = {maKM}";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }

        public bool DeleteKhuyenMai(int maKM)
        {
            string query = $"UPDATE KhuyenMai SET TrangThai = 0 WHERE MaKM = {maKM}";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }
    }
}