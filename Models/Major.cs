using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TuyenSinhOnline.Models
{
    public class Major
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã ngành")]
        [StringLength(20)]
        [Display(Name = "Mã ngành")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng nhập tên ngành")]
        [StringLength(200)]
        [Display(Name = "Tên ngành")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn khoa")]
        [Display(Name = "Khoa")]
        public int FacultyId { get; set; }
        [Display(Name = "Khoa")]
        public Faculty? Faculty { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập chỉ tiêu")]
        [Range(1, 10000, ErrorMessage = "Chỉ tiêu từ 1 đến 10000")]
        [Display(Name = "Chỉ tiêu")]
        public int Quota { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập điểm sàn")]
        [Range(0, 30, ErrorMessage = "Điểm sàn từ 0 đến 30")]
        [Column(TypeName = "decimal(5,2)")]
        [Display(Name = "Điểm sàn")]
        public decimal MinScore { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        [Display(Name = "Điểm chuẩn")]
        public decimal? CutoffScore { get; set; }

        public ICollection<SubjectGroup> SubjectGroups { get; set; } = new List<SubjectGroup>();
        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
