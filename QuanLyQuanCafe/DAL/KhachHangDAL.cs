using System;
using System.Data;

namespace QuanLyQuanCafe.DAL
{
    public class KhachHangDAL : IKhachHangDAL
    {
        private static KhachHangDAL instance;
        public static KhachHangDAL Instance
        {
            get { if (instance == null) instance = new KhachHangDAL(); return instance; }
            private set { instance = value; }
        }

        private KhachHangDAL() { }

        public DataTable GetListKhachHang()
        {
            // Lấy các cột cần thiết hiện lên bảng
            string query = @"SELECT MaKH AS [Mã KH], TenKH AS [Tên Khách Hàng], 
                                    TaiKhoan AS [Tài Khoản], MatKhau AS [Mật Khẩu], 
                                    SDT AS [Số Điện Thoại], DiemTichLuy AS [Điểm] 
                             FROM KhachHang WHERE TrangThai = 1";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public bool InsertKhachHang(string ten, string user, string pass, string sdt)
        {
            // Kiểm tra trùng tài khoản trước khi thêm
            string check = $"SELECT * FROM KhachHang WHERE TaiKhoan = '{user}'";
            if (DataProvider.Instance.ExecuteQuery(check).Rows.Count > 0) return false;

            string query = $"INSERT INTO KhachHang (TenKH, TaiKhoan, MatKhau, SDT, DiemTichLuy) VALUES (N'{ten}', '{user}', '{pass}', '{sdt}', 0)";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }

        public bool UpdateKhachHang(int id, string ten, string user, string pass, string sdt, int diem)
        {
            string query = $"UPDATE KhachHang SET TenKH = N'{ten}', TaiKhoan = '{user}', MatKhau = '{pass}', SDT = '{sdt}', DiemTichLuy = {diem} WHERE MaKH = {id}";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }

        public bool DeleteKhachHang(int id)
        {
            // Xóa mềm: Chuyển trạng thái về 0 thay vì xóa hẳn khỏi DB để giữ lịch sử hóa đơn
            string query = $"UPDATE KhachHang SET TrangThai = 0 WHERE MaKH = {id}";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }
    }
}