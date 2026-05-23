using System.Data;
namespace QuanLyQuanCafe.Models
{
    public class LoaiMonAn
    {
        public int MaLoai { get; set; }
        public string TenLoai { get; set; }

        public LoaiMonAn(DataRow row)
        {
            MaLoai = (int)row["MaLoai"];
            TenLoai = row["TenLoai"].ToString();
        }
    }
}