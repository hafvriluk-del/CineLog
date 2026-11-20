using System.ComponentModel.DataAnnotations;

namespace CineLog.Models;

public class MediaItem
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву фільму або серіалу")]
    [StringLength(150, ErrorMessage = "Назва задовга (максимум 150 символів)")]
    public string Title { get; set; } = "";

    public string TitleSearch { get; set; } = "";

    public string? Annotation { get; set; }

    public MediaType Type { get; set; } = MediaType.Movie;

    [Range(1895, 2030, ErrorMessage = "Рік випуску має бути від 1895 до 2030")]
    public int ReleaseYear { get; set; } = 2024;

    [Range(1, 2000, ErrorMessage = "Тривалість має бути від 1 до 2000 хвилин")]
    public int DurationMinutes { get; set; } = 120;

    [Range(1.0, 10.0, ErrorMessage = "Рейтинг має бути від 1.0 до 10.0")]
    public decimal Rating { get; set; } = 8.0m;

    public DateOnly? WatchedOn { get; set; }

    public bool IsFavorite { get; set; }

    // Зв'язки з довідниками (ЛР 7)
    public int GenreId { get; set; }
    public Genre? Genre { get; set; }

    public int PlatformId { get; set; }
    public Platform? Platform { get; set; }
}
