using System.ComponentModel.DataAnnotations;

namespace Example.Models.ViewModel
{
    public class VMStudent
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập ngày sinh")]
        public DateTime? Birth { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn giới tính")]
        public string? Gender { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập URL hình ảnh")]
        public string? ImgUrl { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập MSSV")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "MSSV phải đúng 10 ký tự")]
        public string? Mssv { get; set; }

        public string? Description { get; set; }
    }
}