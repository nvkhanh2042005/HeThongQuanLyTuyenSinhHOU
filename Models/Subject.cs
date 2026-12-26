using System.ComponentModel.DataAnnotations;

namespace TuyenSinhOnline.Models
{
    public class Subject
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        [Display(Name = "Mã môn")]
        public string Code { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "Tên môn")]
        public string Name { get; set; } = string.Empty;
    }
}
