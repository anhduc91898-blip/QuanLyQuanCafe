using System.Data;
namespace QuanLyQuanCafe.Models
{
    public class Ban
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public string TrangThai { get; set; }

        public Ban(DataRow row)
        {
            MaBan = (int)row["MaBan"];
            TenBan = row["TenBan"].ToString();
            TrangThai = row["TrangThai"].ToString();
        }
    }
}