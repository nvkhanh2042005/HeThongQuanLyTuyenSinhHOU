using System.ComponentModel.DataAnnotations;

namespace TuyenSinhOnline.Models
{
    public class AdmissionRound
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên đợt")]
        [StringLength(100)]
        [Display(Name = "Tên đợt")]
        public string Name { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Ngày bắt đầu")]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày kết thúc")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Đã xét tuyển")]
        public bool IsProcessed { get; set; }

        [Display(Name = "Thời điểm xét")]
        public DateTime? ProcessedAt { get; set; }

        public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
