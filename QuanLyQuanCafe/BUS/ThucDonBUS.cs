using System.Data;
using QuanLyQuanCafe.DAL;

namespace QuanLyQuanCafe.BUS
{
    public class ThucDonBUS
    {
        private static ThucDonBUS instance;
        public static ThucDonBUS Instance
        {
            get { if (instance == null) instance = new ThucDonBUS(); return instance; }
            private set { instance = value; }
        }

        private ThucDonBUS() { }

        public DataTable GetListMonAn()
        {
            return ThucDonDAL.Instance.GetListMonAn();
        }

        public DataTable GetListLoaiMonAn()
        {
            return ThucDonDAL.Instance.GetListLoaiMonAn();
        }

        public bool InsertMonAn(string tenMon, int maLoai, decimal gia, string hinhAnh)
        {
            return ThucDonDAL.Instance.InsertMonAn(tenMon, maLoai, gia, hinhAnh);
        }

        public bool UpdateMonAn(int maMon, string tenMon, int maLoai, decimal gia, string hinhAnh)
        {
            return ThucDonDAL.Instance.UpdateMonAn(maMon, tenMon, maLoai, gia, hinhAnh);
        }

        public bool DeleteMonAn(int maMon)
        {
            return ThucDonDAL.Instance.DeleteMonAn(maMon);
        }
    }
}