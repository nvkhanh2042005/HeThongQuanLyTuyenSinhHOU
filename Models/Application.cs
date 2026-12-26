using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TuyenSinhOnline.Models
{
    public class Application
    {
        public int Id { get; set; }

        [Display(Name = "Đợt tuyển sinh")]
        public int AdmissionRoundId { get; set; }
        public AdmissionRound? AdmissionRound { get; set; }

        public int CandidateId { get; set; }
        public Candidate? Candidate { get; set; }

        [Display(Name = "Ngành")]
        public int MajorId { get; set; }
        public Major? Major { get; set; }

        [Display(Name = "Tổ hợp")]
        public int SubjectGroupId { get; set; }
        public SubjectGroup? SubjectGroup { get; set; }

        [Range(1, 3, ErrorMessage = "Thứ tự nguyện vọng từ 1 đến 3")]
        [Display(Name = "Thứ tự NV")]
        public int Priority { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        [Display(Name = "Điểm xét")]
        public decimal? AdmissionScore { get; set; }

        [Display(Name = "Trạng thái")]
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

        [Display(Name = "Ngày đăng ký")]
        public DateTime AppliedAt { get; set; } = DateTime.Now;
    }
}
