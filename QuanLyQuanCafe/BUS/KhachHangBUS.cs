using System.Data;
using QuanLyQuanCafe.DAL;

namespace QuanLyQuanCafe.BUS
{
    public class KhachHangBUS
    {
        private static KhachHangBUS instance;
        public static KhachHangBUS Instance
        {
            get { if (instance == null) instance = new KhachHangBUS(); return instance; }
            private set { instance = value; }
        }

        private KhachHangBUS() { }

        public DataTable GetListKhachHang() => KhachHangDAL.Instance.GetListKhachHang();

        public bool ThemKH(string ten, string user, string pass, string sdt)
        {
            if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(user)) return false;
            return KhachHangDAL.Instance.InsertKhachHang(ten, user, pass, sdt);
        }

        public bool SuaKH(int id, string ten, string user, string pass, string sdt, int diem)
        {
            return KhachHangDAL.Instance.UpdateKhachHang(id, ten, user, pass, sdt, diem);
        }

        public bool XoaKH(int id) => KhachHangDAL.Instance.DeleteKhachHang(id);
    }
}