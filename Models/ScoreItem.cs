using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TuyenSinhOnline.Models
{
    public class ScoreItem
    {
        public int SubjectId { get; set; }

        [ValidateNever]
        public string SubjectName { get; set; } = string.Empty;

        [Range(0, 10, ErrorMessage = "Điểm từ 0 đến 10")]
        public decimal? Score { get; set; }
    }
}