using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TuyenSinhOnline.Models
{
    public class Candidate
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public IdentityUser? User { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [StringLength(100)]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Ngày sinh")]
        public DateTime DateOfBirth { get; set; }

        [StringLength(10)]
        [Display(Name = "Giới tính")]
        public string? Gender { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số CCCD")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "CCCD gồm đúng 12 chữ số")]
        [Display(Name = "Số CCCD")]
        public string IdentityNumber { get; set; } = string.Empty;

        [Phone]
        [StringLength(15)]
        [Display(Name = "Số điện thoại")]
        public string? PhoneNumber { get; set; }

        [StringLength(300)]
        [Display(Name = "Địa chỉ")]
        public string? Address { get; set; }

        [Display(Name = "Khu vực")]
        public Region Region { get; set; } = Region.KV3;

        [Display(Name = "Đối tượng ưu tiên")]
        public PriorityGroup PriorityGroup { get; set; } = PriorityGroup.None;

        [Display(Name = "Ngày nộp hồ sơ")]
        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public ICollection<ExamScore> ExamScores { get; set; } = new List<ExamScore>();
        public ICollection<Application> Applications { get; set; } = new List<Application>();

        [NotMapped]
        [Display(Name = "Điểm ưu tiên")]
        public decimal PriorityPoints =>
            (Region switch
            {
                Region.KV1 => 0.75m,
                Region.KV2NT => 0.5m,
                Region.KV2 => 0.25m,
                _ => 0m
            })
            + (PriorityGroup switch
            {
                PriorityGroup.Group1 => 2.0m,
                PriorityGroup.Group2 => 1.0m,
                _ => 0m
            });
    }
}
