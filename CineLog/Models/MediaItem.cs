namespace CineLog.Models;

public class MediaItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Annotation { get; set; }
    public MediaType Type { get; set; } = MediaType.Movie;
    public int ReleaseYear { get; set; } = 2024;
    public int DurationMinutes { get; set; } = 120;
    public decimal Rating { get; set; } = 8.0m;
    public DateOnly? WatchedOn { get; set; }
    public bool IsFavorite { get; set; }
}
