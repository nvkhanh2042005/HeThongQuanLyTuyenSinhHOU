using System.ComponentModel.DataAnnotations;

namespace TuyenSinhOnline.Models
{
    public class Faculty
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã khoa")]
        [StringLength(20)]
        [Display(Name = "Mã khoa")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên khoa")]
        [StringLength(200)]
        [Display(Name = "Tên khoa")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn trường")]
        [Display(Name = "Trường")]
        public int SchoolId { get; set; }
        [Display(Name = "Trường")]
        public School? School { get; set; }

        public ICollection<Major> Majors { get; set; } = new List<Major>();
    }
}
