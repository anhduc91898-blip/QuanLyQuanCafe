using System;
using System.Data;
using QuanLyQuanCafe.DAL;

namespace QuanLyQuanCafe.BUS
{
    public class ThongKeBUS
    {
        private static ThongKeBUS instance;
        public static ThongKeBUS Instance
        {
            get { if (instance == null) instance = new ThongKeBUS(); return instance; }
            private set { instance = value; }
        }

        private ThongKeBUS() { }

        public DataTable GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            return ThongKeDAL.Instance.GetDoanhThuTheoNgay(tuNgay, denNgay);
        }

        public DataTable GetTopMonBanChay(DateTime tuNgay, DateTime denNgay)
        {
            return ThongKeDAL.Instance.GetTopMonBanChay(tuNgay, denNgay);
        }

        public DataTable GetTongQuan(DateTime tuNgay, DateTime denNgay)
        {
            return ThongKeDAL.Instance.GetTongQuan(tuNgay, denNgay);
        }
    }
}