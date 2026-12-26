using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TuyenSinhOnline.Models
{
    public class ScoreEntryViewModel
    {
        public int CandidateId { get; set; }

        [ValidateNever]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; } = string.Empty;

        [ValidateNever]
        [Display(Name = "Số CCCD")]
        public string IdentityNumber { get; set; } = string.Empty;

        public List<ScoreItem> Items { get; set; } = new();
    }
}