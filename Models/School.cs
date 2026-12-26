using System.ComponentModel.DataAnnotations;

namespace TuyenSinhOnline.Models
{
    public class School
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã trường")]
        [StringLength(20)]
        [Display(Name = "Mã trường")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên trường")]
        [StringLength(200)]
        [Display(Name = "Tên trường")]
        public string Name { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Địa chỉ")]
        public string? Address { get; set; }

        public ICollection<Faculty> Faculties { get; set; } = new List<Faculty>();
    }
}
