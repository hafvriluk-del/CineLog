using CineLog.Models;

namespace CineLog.Data;

public static class DbInitializer
{
    public static async Task SeedAsync(CineLogContext db)
    {
        if (db.MediaItems.Any()) return;

        var items = new List<MediaItem>
        {
            new() { Title = "Початок (Inception)", Type = MediaType.Movie, ReleaseYear = 2010, DurationMinutes = 148, Rating = 8.8m, WatchedOn = new DateOnly(2025, 1, 15), IsFavorite = true, Annotation = "Шпигун краде таємниці з підсвідомості через сни." },
            new() { Title = "Інтерстеллар (Interstellar)", Type = MediaType.Movie, ReleaseYear = 2014, DurationMinutes = 169, Rating = 8.7m, WatchedOn = new DateOnly(2025, 2, 20), IsFavorite = true, Annotation = "Пошук нового дому для людства крізь кротовину в космосі." },
            new() { Title = "Дюна: Частина друга", Type = MediaType.Movie, ReleaseYear = 2024, DurationMinutes = 166, Rating = 8.6m, WatchedOn = new DateOnly(2025, 3, 10), IsFavorite = true, Annotation = "Продовження саги про пустельну планету Арракіс." },
            new() { Title = "Чорнобиль (Chernobyl)", Type = MediaType.Series, ReleaseYear = 2019, DurationMinutes = 330, Rating = 9.4m, WatchedOn = new DateOnly(2025, 4, 26), IsFavorite = true, Annotation = "Історична хроніка катастрофи на ЧАЕС та подвигу ліквідаторів." },
            new() { Title = "Пуститися берега (Breaking Bad)", Type = MediaType.Series, ReleaseYear = 2008, DurationMinutes = 3000, Rating = 9.5m, WatchedOn = new DateOnly(2025, 5, 15), IsFavorite = true, Annotation = "Вчитель хімії розпочинає небезпечний кримінальний бізнес." },
            new() { Title = "Темний лицар", Type = MediaType.Movie, ReleaseYear = 2008, DurationMinutes = 152, Rating = 9.0m, WatchedOn = new DateOnly(2025, 6, 1), IsFavorite = true, Annotation = "Бетмен проти Джокера за майбутнє Ґотема." },
            new() { Title = "Джон Уік 4", Type = MediaType.Movie, ReleaseYear = 2023, DurationMinutes = 169, Rating = 7.8m, WatchedOn = new DateOnly(2025, 7, 12), IsFavorite = false, Annotation = "Культовий найманець кидає виклик Правлінню Кланів." },
            new() { Title = "Опенгеймер", Type = MediaType.Movie, ReleaseYear = 2023, DurationMinutes = 180, Rating = 8.9m, WatchedOn = new DateOnly(2025, 8, 25), IsFavorite = true, Annotation = "Історія створення першої атомної бомби." },
            new() { Title = "Тед Лассо", Type = MediaType.Series, ReleaseYear = 2020, DurationMinutes = 1200, Rating = 8.8m, WatchedOn = new DateOnly(2025, 9, 30), IsFavorite = true, Annotation = "Американський тренер очолює англійський футбольний клуб." },
            new() { Title = "Готель Гранд Будапешт", Type = MediaType.Movie, ReleaseYear = 2014, DurationMinutes = 99, Rating = 8.1m, WatchedOn = new DateOnly(2025, 10, 18), IsFavorite = false, Annotation = "Пригоди консьєржа та юного портьє у вигаданій країні." },
            new() { Title = "Сім (Se7en)", Type = MediaType.Movie, ReleaseYear = 1995, DurationMinutes = 127, Rating = 8.6m, WatchedOn = new DateOnly(2025, 11, 5), IsFavorite = true, Annotation = "Два детективи шукають маніяка, що карає за смертні гріхи." },
            new() { Title = "Чорне дзеркало", Type = MediaType.Series, ReleaseYear = 2011, DurationMinutes = 1500, Rating = 8.8m, WatchedOn = new DateOnly(2025, 12, 10), IsFavorite = true, Annotation = "Антологія про темні сторони сучасних цифрових технологій." },
            new() { Title = "Віднесені привидами", Type = MediaType.Anime, ReleaseYear = 2001, DurationMinutes = 125, Rating = 8.6m, WatchedOn = new DateOnly(2026, 1, 14), IsFavorite = true, Annotation = "Шедевр Міядзакі про дівчинку Тіхіро у чарівному світі духів." },
            new() { Title = "Аркейн (Arcane)", Type = MediaType.Anime, ReleaseYear = 2021, DurationMinutes = 720, Rating = 9.0m, WatchedOn = new DateOnly(2026, 2, 2), IsFavorite = true, Annotation = "Дві сестри опиняються по різні боки конфлікту між містами." },
            new() { Title = "Планета Земля II", Type = MediaType.Documentary, ReleaseYear = 2016, DurationMinutes = 300, Rating = 9.5m, WatchedOn = new DateOnly(2026, 2, 20), IsFavorite = true, Annotation = "Визначний документальний серіал про дику природу нашої планети." }
        };

        db.MediaItems.AddRange(items);
        await db.SaveChangesAsync();
    }
}
