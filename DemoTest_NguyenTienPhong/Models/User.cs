using System.ComponentModel.DataAnnotations;

namespace DemoTest_NguyenTienPhong.Models
{
    public class User
    {
        public string Ma { get; set; } // Mã người dùng

        [Required]
        public string HoTen { get; set; }

        public DateTime NgaySinh { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string DienThoai { get; set; }

        public string DiaChi { get; set; }
    }
}
