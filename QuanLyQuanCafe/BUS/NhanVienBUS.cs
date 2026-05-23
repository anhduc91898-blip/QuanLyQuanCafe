using System;
using System.Data;
using QuanLyQuanCafe.DAL;

namespace QuanLyQuanCafe.BUS
{
    public class NhanVienBUS
    {
        private static NhanVienBUS instance;
        public static NhanVienBUS Instance
        {
            get { if (instance == null) instance = new NhanVienBUS(); return instance; }
            private set { instance = value; }
        }

        private NhanVienBUS() { }

        public DataTable GetListNhanVien() => NhanVienDAL.Instance.GetListNhanVien();

        public bool ThemNV(string tenNV, string taiKhoan, string matKhau, string quyen, string boPhan, DateTime ngaySinh, string sdt)
        {
            if (string.IsNullOrEmpty(tenNV) || string.IsNullOrEmpty(taiKhoan) || string.IsNullOrEmpty(matKhau)) return false;
            return NhanVienDAL.Instance.InsertNhanVien(tenNV, taiKhoan, matKhau, quyen, boPhan, ngaySinh, sdt);
        }

        public bool SuaNV(int maNV, string tenNV, string taiKhoan, string matKhau, string quyen, string boPhan, DateTime ngaySinh, string sdt)
        {
            if (string.IsNullOrEmpty(tenNV) || string.IsNullOrEmpty(taiKhoan) || string.IsNullOrEmpty(matKhau)) return false;
            return NhanVienDAL.Instance.UpdateNhanVien(maNV, tenNV, taiKhoan, matKhau, quyen, boPhan, ngaySinh, sdt);
        }

        public bool XoaNV(int maNV) => NhanVienDAL.Instance.DeleteNhanVien(maNV);
    }
}