using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TuyenSinhOnline.Models
{
    public class ExamScore
    {
        public int Id { get; set; }

        public int CandidateId { get; set; }
        public Candidate? Candidate { get; set; }

        [Display(Name = "Môn thi")]
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }

        [Range(0, 10, ErrorMessage = "Điểm từ 0 đến 10")]
        [Column(TypeName = "decimal(4,2)")]
        [Display(Name = "Điểm")]
        public decimal Score { get; set; }
    }
}
