using System;
using System.Data;
using QuanLyQuanCafe.Models;

namespace QuanLyQuanCafe.DAL
{
    public interface ITaiKhoanDAL
    {
        TaiKhoanModel Login(string username, string password);
    }
}
