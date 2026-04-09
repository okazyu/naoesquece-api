namespace NaoEsquece_api.Models
{
    public class Meetings
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime? StartAt { get; set; }
        public DateTime? EndAt { get; set; }
        public string? Link { get; set; }
        public string? SourceText { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    }
}
