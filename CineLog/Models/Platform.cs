using System.ComponentModel.DataAnnotations;

namespace CineLog.Models;

public class Platform
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Зазначте назву платформи")]
    [StringLength(50, ErrorMessage = "Назва платформи не може перевищувати 50 символів")]
    public string Name { get; set; } = "";

    public string? Url { get; set; }
}
