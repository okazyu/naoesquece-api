namespace NaoEsquece_api.DTOs
{
    public class CreateMeetingDto
    {
        public string Title { get; set; } = string.Empty;
        public DateTime? StartAt { get; set; }
        public DateTime? EndAt { get; set; }
        public string? Link { get; set; }
        public string? SourceText { get; set; }
    }
}
