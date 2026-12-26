using System.ComponentModel.DataAnnotations;

namespace TuyenSinhOnline.Models
{
    public class SubjectGroup
    {
        public int Id { get; set; }

        [Required, StringLength(10)]
        [Display(Name = "Mã tổ hợp")]
        public string Code { get; set; } = string.Empty;

        [Display(Name = "Môn 1")]
        public int Subject1Id { get; set; }
        public Subject? Subject1 { get; set; }

        [Display(Name = "Môn 2")]
        public int Subject2Id { get; set; }
        public Subject? Subject2 { get; set; }

        [Display(Name = "Môn 3")]
        public int Subject3Id { get; set; }
        public Subject? Subject3 { get; set; }

        public ICollection<Major> Majors { get; set; } = new List<Major>();
    }
}
