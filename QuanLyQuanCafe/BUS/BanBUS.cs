using System;
using System.Collections.Generic;
using System.Data;
using QuanLyQuanCafe.DAL;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.BUS
{
    public class BanBUS
    {
        private static BanBUS instance;
        public static BanBUS Instance
        {
            get { if (instance == null) instance = new BanBUS(); return instance; }
            private set { instance = value; }
        }

        private BanBUS() { }

        // 1. Lấy danh sách hiển thị lên DataGridView (ĐÃ DỊCH SANG TIẾNG VIỆT CÓ DẤU)
        public DataTable GetAllBan()
        {
            string query = @"SELECT MaBan AS [Mã Bàn], TenBan AS [Tên Bàn], 
                                    CASE TrangThai 
                                        WHEN 'Trong' THEN N'Trống' 
                                        WHEN 'DangSuDung' THEN N'Đang sử dụng' 
                                        WHEN 'DaDat' THEN N'Đã đặt' 
                                        ELSE TrangThai 
                                    END AS [Trạng Thái] 
                             FROM Ban";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        // 2. Thêm bàn mới
        public bool ThemBan(string tenBan, string trangThai)
        {
            string checkQuery = $"SELECT * FROM Ban WHERE TenBan = N'{tenBan}'";
            if (DataProvider.Instance.ExecuteQuery(checkQuery).Rows.Count > 0)
                return false;

            string query = $"INSERT INTO Ban (TenBan, TrangThai) VALUES (N'{tenBan}', N'{trangThai}')";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }

        // 3. Sửa thông tin bàn
        public bool SuaBan(int maBan, string tenBan, string trangThai)
        {
            string query = $"UPDATE Ban SET TenBan = N'{tenBan}', TrangThai = N'{trangThai}' WHERE MaBan = {maBan}";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }

        // 4. Xóa bàn
        public bool XoaBan(int maBan)
        {
            string checkQuery = $"SELECT * FROM Ban WHERE MaBan = {maBan} AND TrangThai = 'DangSuDung'";
            if (DataProvider.Instance.ExecuteQuery(checkQuery).Rows.Count > 0)
                return false;

            string query = $"DELETE FROM Ban WHERE MaBan = {maBan}";
            DataProvider.Instance.ExecuteQuery(query);
            return true;
        }
    }
}