namespace TuyenSinhOnline.Models
{
    public class StatRow
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Parent { get; set; }
        public int Quota { get; set; }
        public int Applications { get; set; }
        public int Candidates { get; set; }
        public int Admitted { get; set; }
        public decimal? Cutoff { get; set; }
    }
}