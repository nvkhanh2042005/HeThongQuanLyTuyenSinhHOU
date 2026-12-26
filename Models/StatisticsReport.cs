namespace TuyenSinhOnline.Models
{
    public class StatisticsReport
    {
        public int RoundId { get; set; }
        public string RoundName { get; set; } = string.Empty;
        public bool IsProcessed { get; set; }
        public DateTime GeneratedAt { get; set; }
        public List<StatRow> Schools { get; set; } = new();
        public List<StatRow> Faculties { get; set; } = new();
        public List<StatRow> Majors { get; set; } = new();
    }
}