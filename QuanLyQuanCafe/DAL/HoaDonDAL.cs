using System;
using System.Data;

namespace QuanLyQuanCafe.DAL
{
    public class HoaDonDAL : IHoaDonDAL
    {
        private static HoaDonDAL instance;
        public static HoaDonDAL Instance
        {
            get { if (instance == null) instance = new HoaDonDAL(); return instance; }
            private set { instance = value; }
        }

        private HoaDonDAL() { }

        // Lấy danh sách hóa đơn theo khoảng thời gian
        public DataTable GetListHoaDonByDate(DateTime tuNgay, DateTime denNgay)
        {
            string query = $@"SELECT h.MaHD AS [Mã HĐ], b.TenBan AS [Bàn], nv.TenNV AS [Nhân Viên], 
                                     ISNULL(kh.TenKH, N'Khách vãng lai') AS [Khách Hàng],
                                     h.NgayLap AS [Ngày Lập], h.TongTien AS [Tổng Tiền], 
                                     h.GiamGia AS [Giảm Giá], h.ThanhToan AS [Thanh Toán]
                              FROM HoaDon h
                              JOIN Ban b ON h.MaBan = b.MaBan
                              JOIN NhanVien nv ON h.MaNV = nv.MaNV
                              LEFT JOIN KhachHang kh ON h.MaKH = kh.MaKH
                              WHERE CAST(h.NgayLap AS DATE) >= '{tuNgay:yyyy-MM-dd}' 
                                AND CAST(h.NgayLap AS DATE) <= '{denNgay:yyyy-MM-dd}' 
                                AND h.TrangThai = 1
                              ORDER BY h.NgayLap DESC";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        // Lấy chi tiết món ăn của 1 hóa đơn cụ thể (Dùng Stored Procedure đã viết trong SQL)
        public DataTable GetChiTietHoaDon(int maHD)
        {
            return DataProvider.Instance.ExecuteQuery($"EXEC sp_InHoaDon @MaHD = {maHD}");
        }
    }
}