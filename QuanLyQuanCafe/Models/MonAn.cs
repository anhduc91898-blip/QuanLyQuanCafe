using System;
using System.Data;

namespace QuanLyQuanCafe.Models
{
    public class MonAn
    {
        public int MaMon { get; set; }
        public string TenMon { get; set; }
        public decimal Gia { get; set; }
        public string HinhAnh { get; set; } 

        public MonAn(DataRow row)
        {
            MaMon = (int)row["MaMon"];
            TenMon = row["TenMon"].ToString();
            Gia = Convert.ToDecimal(row["Gia"]);
            HinhAnh = row["HinhAnh"].ToString(); 
        }
    }
}