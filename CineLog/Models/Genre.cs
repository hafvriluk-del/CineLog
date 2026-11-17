using System.ComponentModel.DataAnnotations;

namespace CineLog.Models;

public class Genre
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву жанру")]
    [StringLength(50, ErrorMessage = "Назва жанру не може перевищувати 50 символів")]
    public string Name { get; set; } = "";

    public string? Description { get; set; }
}
