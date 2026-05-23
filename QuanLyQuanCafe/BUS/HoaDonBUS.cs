using System;
using System.Data;
using QuanLyQuanCafe.DAL;

namespace QuanLyQuanCafe.BUS
{
    public class HoaDonBUS
    {
        private static HoaDonBUS instance;
        public static HoaDonBUS Instance
        {
            get { if (instance == null) instance = new HoaDonBUS(); return instance; }
            private set { instance = value; }
        }

        private HoaDonBUS() { }

        public DataTable GetListHoaDonByDate(DateTime tuNgay, DateTime denNgay)
        {
            return HoaDonDAL.Instance.GetListHoaDonByDate(tuNgay, denNgay);
        }

        public DataTable GetChiTietHoaDon(int maHD)
        {
            return HoaDonDAL.Instance.GetChiTietHoaDon(maHD);
        }
    }
}