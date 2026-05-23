using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using QuanLyQuanCafe.DAL;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.BUS
{
    public class BanHangBUS
    {
        private static BanHangBUS instance;
        public static BanHangBUS Instance
        {
            get { if (instance == null) instance = new BanHangBUS(); return instance; }
            private set { instance = value; }
        }
        private BanHangBUS() { }

        public List<Ban> GetListBan()
        {
            List<Ban> list = new List<Ban>();
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT * FROM Ban ORDER BY TenBan");
            foreach (DataRow row in data.Rows) list.Add(new Ban(row));
            return list;
        }

        // ================= LUỒNG PHA CHẾ =================
        // 1. Lấy danh sách các bàn có đơn chưa pha xong, xếp theo thời gian (cũ nhất lên trước)
        public List<Ban> GetListBanChoPhaChe()
        {
            List<Ban> list = new List<Ban>();
            string query = @"
                SELECT b.* FROM Ban b 
                JOIN HoaDon h ON b.MaBan = h.MaBan 
                WHERE b.TrangThai = 'DangSuDung' 
                  AND h.TrangThai = 0 
                  AND h.TrangThaiPhaChe = 0
                ORDER BY h.NgayLap ASC";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);
            foreach (DataRow row in data.Rows) list.Add(new Ban(row));
            return list;
        }

        // 2. Cập nhật trạng thái khi Pha chế ấn "ĐÃ XONG"
        public void CapNhatTrangThaiPhaChe(int maHD)
        {
            DataProvider.Instance.ExecuteQuery($"UPDATE HoaDon SET TrangThaiPhaChe = 1 WHERE MaHD = {maHD}");
        }
        // ==================================================

        public List<LoaiMonAn> GetListLoaiMonAn()
        {
            List<LoaiMonAn> list = new List<LoaiMonAn>();
            DataTable data = DataProvider.Instance.ExecuteQuery("SELECT * FROM LoaiMonAn ORDER BY TenLoai");
            foreach (DataRow row in data.Rows) list.Add(new LoaiMonAn(row));
            return list;
        }

        public List<MonAn> GetListMonAnByLoai(int maLoai)
        {
            List<MonAn> list = new List<MonAn>();
            DataTable data = DataProvider.Instance.ExecuteQuery($"SELECT * FROM MonAn WHERE MaLoai = {maLoai} AND TrangThai = 1 ORDER BY TenMon");
            foreach (DataRow row in data.Rows) list.Add(new MonAn(row));
            return list;
        }

        public void UpdateTrangThaiBan(int maBan, string trangThai)
        {
            DataProvider.Instance.ExecuteQuery($"UPDATE Ban SET TrangThai = N'{trangThai}' WHERE MaBan = {maBan}");
        }

        public int GetUnpaidBillIDByTable(int maBan)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery($"SELECT MaHD FROM HoaDon WHERE MaBan = {maBan} AND TrangThai = 0");
            if (data.Rows.Count > 0) return (int)data.Rows[0]["MaHD"];
            return -1;
        }

        public void InsertBill(int maBan, int maNV)
        {
            // Đã fix đúng CSDL: Thêm TrangThaiPhaChe = 0 khi tạo mới
            string query = $"INSERT INTO HoaDon (MaBan, MaNV, NgayLap, TrangThai, TrangThaiPhaChe) VALUES ({maBan}, {maNV}, GETDATE(), 0, 0)";
            DataProvider.Instance.ExecuteQuery(query);
        }

        public void InsertBillInfo(int maHD, int maMon, int soLuong, decimal donGia)
        {
            DataTable data = DataProvider.Instance.ExecuteQuery($"SELECT * FROM ChiTietHoaDon WHERE MaHD = {maHD} AND MaMon = {maMon}");

            if (data.Rows.Count > 0)
            {
                int newCount = (int)data.Rows[0]["SoLuong"] + soLuong;
                if (newCount > 0)
                    DataProvider.Instance.ExecuteQuery($"UPDATE ChiTietHoaDon SET SoLuong = {newCount} WHERE MaHD = {maHD} AND MaMon = {maMon}");
                else
                    DataProvider.Instance.ExecuteQuery($"DELETE FROM ChiTietHoaDon WHERE MaHD = {maHD} AND MaMon = {maMon}");
            }
            else if (soLuong > 0)
            {
                string query = $"INSERT INTO ChiTietHoaDon (MaHD, MaMon, SoLuong, DonGia) VALUES ({maHD}, {maMon}, {soLuong}, {donGia})";
                DataProvider.Instance.ExecuteQuery(query);
            }

            // Quan trọng: Nếu Order thêm món mới hoặc sửa bill, đẩy nó lại về màn hình chờ của Pha Chế
            DataProvider.Instance.ExecuteQuery($"UPDATE HoaDon SET TrangThaiPhaChe = 0 WHERE MaHD = {maHD}");
        }

        public DataTable GetListBillInfo(int maHD)
        {
            string query = $@"SELECT m.TenMon, ct.SoLuong, ct.DonGia, (ct.SoLuong * ct.DonGia) as ThanhTien 
                             FROM ChiTietHoaDon ct JOIN MonAn m ON ct.MaMon = m.MaMon 
                             WHERE ct.MaHD = {maHD}";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public bool ThanhToanHoaDon(int maHD, decimal tongTien, decimal giamGia, decimal thanhToan)
        {
            try
            {
                string query = $"UPDATE HoaDon SET TongTien = {tongTien}, GiamGia = {giamGia}, ThanhToan = {thanhToan}, TrangThai = 1 WHERE MaHD = {maHD}";
                DataProvider.Instance.ExecuteQuery(query);
                return true;
            }
            catch { return false; }
        }
    }
}