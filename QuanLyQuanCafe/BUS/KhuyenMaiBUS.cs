using System;
using System.Data;
using QuanLyQuanCafe.DAL;

namespace QuanLyQuanCafe.BUS
{
    public class KhuyenMaiBUS
    {
        #region Singleton Pattern
        // ĐÂY CHÍNH LÀ ĐOẠN KHAI BÁO INSTANCE MÀ CHƯƠNG TRÌNH ĐANG TÌM KIẾM
        private static KhuyenMaiBUS instance;
        public static KhuyenMaiBUS Instance
        {
            get
            {
                if (instance == null) instance = new KhuyenMaiBUS();
                return instance;
            }
            private set { instance = value; }
        }

        private KhuyenMaiBUS() { }
        #endregion

        // Lấy danh sách
        public DataTable GetListKhuyenMai()
        {
            return KhuyenMaiDAL.Instance.GetListKhuyenMai();
        }

        // Thêm mới
        public bool ThemKM(string tenKM, int phanTram, DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            if (string.IsNullOrWhiteSpace(tenKM)) return false;
            if (phanTram < 0 || phanTram > 100) return false;
            if (ngayBatDau > ngayKetThuc) return false; // Lỗi logic thời gian

            return KhuyenMaiDAL.Instance.InsertKhuyenMai(tenKM, phanTram, ngayBatDau, ngayKetThuc);
        }

        // Cập nhật
        public bool SuaKM(int maKM, string tenKM, int phanTram, DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            if (string.IsNullOrWhiteSpace(tenKM)) return false;
            if (phanTram < 0 || phanTram > 100) return false;
            if (ngayBatDau > ngayKetThuc) return false;

            return KhuyenMaiDAL.Instance.UpdateKhuyenMai(maKM, tenKM, phanTram, ngayBatDau, ngayKetThuc);
        }

        // Xóa
        public bool XoaKM(int maKM)
        {
            return KhuyenMaiDAL.Instance.DeleteKhuyenMai(maKM);
        }
    }
}