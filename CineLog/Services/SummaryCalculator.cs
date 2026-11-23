using System.Globalization;
using Microsoft.EntityFrameworkCore;
using CineLog.Models;

namespace CineLog.Services;

public record SummaryRow(string Name, int Count, decimal Total, double AverageRating = 0);

public static class SummaryCalculator
{
    public static async Task<List<SummaryRow>> ByGenreAsync(IQueryable<MediaItem> query) =>
        await query
            .GroupBy(x => x.Genre!.Name)
            .OrderByDescending(g => g.Count())
            .Select(g => new SummaryRow(
                g.Key,
                g.Count(),
                g.Sum(x => x.DurationMinutes),
                Math.Round(g.Average(x => (double)x.Rating), 1)))
            .ToListAsync();

    public static async Task<List<SummaryRow>> ByMonthAsync(IQueryable<MediaItem> query)
    {
        var raw = await query
            .Where(x => x.WatchedOn != null)
            .GroupBy(x => new { Year = x.WatchedOn!.Value.Year, Month = x.WatchedOn!.Value.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count(),
                TotalDuration = g.Sum(x => x.DurationMinutes),
                AvgRating = Math.Round(g.Average(x => (double)x.Rating), 1)
            })
            .ToListAsync();

        return raw
            .OrderBy(r => r.Year).ThenBy(r => r.Month)
            .Select(r => new SummaryRow(
                $"{r.Month:D2}.{r.Year}",
                r.Count,
                r.TotalDuration,
                r.AvgRating))
            .ToList();
    }

    public static async Task<SummaryRow> TotalAsync(IQueryable<MediaItem> query)
    {
        int count = await query.CountAsync();
        decimal totalMinutes = count > 0 ? await query.SumAsync(x => x.DurationMinutes) : 0;
        double avgRating = count > 0 ? Math.Round(await query.AverageAsync(x => (double)x.Rating), 1) : 0;
        return new SummaryRow("Усього", count, totalMinutes, avgRating);
    }

    public static string CalculateBingeForecast(int plannedCount, int averageDurationMinutes = 110)
    {
        if (plannedCount <= 0) return "Список очікування порожній. Усі стрічки переглянуто!";
        int totalMins = plannedCount * averageDurationMinutes;
        double totalHours = totalMins / 60.0;
        int daysAt2HoursPerDay = (int)Math.Ceiling(totalHours / 2.0);
        return $"{plannedCount} стрічок потребують ~{totalHours.ToString("F1", CultureInfo.InvariantCulture)} год. перегляду (при темпі 2 год/день це займе {daysAt2HoursPerDay} дн.)";
    }

    public static string GenerateCsv(List<MediaItem> items)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("ID;Назва;Тип;Рік;Тривалість(хв);Рейтинг;Жанр;Платформа;Дата перегляду");
        foreach (var item in items)
        {
            string safeTitle = item.Title.Replace(";", " ");
            string genreName = item.Genre != null ? item.Genre.Name : "";
            string platformName = item.Platform != null ? item.Platform.Name : "";
            string watched = item.WatchedOn.HasValue ? item.WatchedOn.Value.ToString("yyyy-MM-dd") : "";
            sb.AppendLine($"{item.Id};{safeTitle};{item.Type};{item.ReleaseYear};{item.DurationMinutes};{item.Rating};{genreName};{platformName};{watched}");
        }
        return sb.ToString();
    }
}
