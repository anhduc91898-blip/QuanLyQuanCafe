using System;
using System.Data;

namespace QuanLyQuanCafe.DAL
{
    public class ThucDonDAL : IThucDonDAL
    {
        private static ThucDonDAL instance;
        public static ThucDonDAL Instance
        {
            get { if (instance == null) instance = new ThucDonDAL(); return instance; }
            private set { instance = value; }
        }

        private ThucDonDAL() { }

        // Lấy danh sách món ăn kèm theo tên loại món
        public DataTable GetListMonAn()
        {
            string query = @"SELECT m.MaMon AS [Mã Món], m.TenMon AS [Tên Món], l.TenLoai AS [Loại Món], 
                                    m.Gia AS [Đơn Giá], m.HinhAnh AS [Hình Ảnh]
                             FROM MonAn m 
                             JOIN LoaiMonAn l ON m.MaLoai = l.MaLoai";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        // Lấy danh sách danh mục để đổ vào ComboBox
        public DataTable GetListLoaiMonAn()
        {
            string query = "SELECT * FROM LoaiMonAn";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public bool InsertMonAn(string tenMon, int maLoai, decimal gia, string hinhAnh)
        {
            string query = $"INSERT INTO MonAn (TenMon, MaLoai, Gia, HinhAnh) VALUES (N'{tenMon}', {maLoai}, {gia}, N'{hinhAnh}')";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }

        public bool UpdateMonAn(int maMon, string tenMon, int maLoai, decimal gia, string hinhAnh)
        {
            string query = $"UPDATE MonAn SET TenMon = N'{tenMon}', MaLoai = {maLoai}, Gia = {gia}, HinhAnh = N'{hinhAnh}' WHERE MaMon = {maMon}";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }

        public bool DeleteMonAn(int maMon)
        {
            
            string checkQuery = $"SELECT * FROM ChiTietHoaDon WHERE MaMon = {maMon}";
            if (DataProvider.Instance.ExecuteQuery(checkQuery).Rows.Count > 0)
            {
                return false; 
            }

            string query = $"DELETE FROM MonAn WHERE MaMon = {maMon}";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }
    }
}