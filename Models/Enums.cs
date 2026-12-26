using System.ComponentModel.DataAnnotations;

namespace TuyenSinhOnline.Models
{
    public enum Region
    {
        [Display(Name = "KV1")] KV1 = 1,
        [Display(Name = "KV2-NT")] KV2NT = 2,
        [Display(Name = "KV2")] KV2 = 3,
        [Display(Name = "KV3")] KV3 = 4
    }

    public enum PriorityGroup
    {
        [Display(Name = "Không có")] None = 0,
        [Display(Name = "Nhóm UT1 (+2.0)")] Group1 = 1,
        [Display(Name = "Nhóm UT2 (+1.0)")] Group2 = 2
    }

    public enum ApplicationStatus
    {
        [Display(Name = "Chờ xét")] Pending = 0,
        [Display(Name = "Trúng tuyển")] Admitted = 1,
        [Display(Name = "Không trúng tuyển")] Rejected = 2
    }
}
