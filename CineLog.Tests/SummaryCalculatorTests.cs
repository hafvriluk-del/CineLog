using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using CineLog.Data;
using CineLog.Models;
using CineLog.Services;
using Xunit;

namespace CineLog.Tests;

public class SummaryCalculatorTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly CineLogContext _db;

    public SummaryCalculatorTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<CineLogContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new CineLogContext(options);
        _db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task ByGenreForEmptySetReturnsNoRows()
    {
        var result = await SummaryCalculator.ByGenreAsync(_db.MediaItems);
        Assert.Empty(result);
    }

    [Fact]
    public async Task MediaOfOneGenreMergeIntoSingleRow()
    {
        var genre = new Genre { Name = "Фантастика" };
        var platform = new Platform { Name = "Netflix" };
        _db.Genres.Add(genre);
        _db.Platforms.Add(platform);

        _db.MediaItems.AddRange(
            new MediaItem { Title = "Початок", ReleaseYear = 2010, DurationMinutes = 148, Rating = 8.8m, Genre = genre, Platform = platform },
            new MediaItem { Title = "Інтерстеллар", ReleaseYear = 2014, DurationMinutes = 169, Rating = 8.7m, Genre = genre, Platform = platform }
        );
        await _db.SaveChangesAsync();

        var result = await SummaryCalculator.ByGenreAsync(_db.MediaItems);
        var row = Assert.Single(result);
        Assert.Equal("Фантастика", row.Name);
        Assert.Equal(2, row.Count);
        Assert.Equal(317, row.Total);
    }

    [Fact]
    public async Task TotalAsyncSumsCorrectlyAcrossItems()
    {
        var genre = new Genre { Name = "Драма" };
        var platform = new Platform { Name = "Megogo" };
        _db.Genres.Add(genre);
        _db.Platforms.Add(platform);

        _db.MediaItems.AddRange(
            new MediaItem { Title = "Фільм А", ReleaseYear = 2020, DurationMinutes = 100, Rating = 8.0m, Genre = genre, Platform = platform },
            new MediaItem { Title = "Фільм Б", ReleaseYear = 2021, DurationMinutes = 120, Rating = 9.0m, Genre = genre, Platform = platform }
        );
        await _db.SaveChangesAsync();

        var total = await SummaryCalculator.TotalAsync(_db.MediaItems);
        Assert.Equal(2, total.Count);
        Assert.Equal(220, total.Total);
        Assert.Equal(8.5, total.AverageRating);
    }

    [Fact]
    public async Task ByMonthAsyncGroupsByYearAndMonth()
    {
        var genre = new Genre { Name = "Бойовик" };
        var platform = new Platform { Name = "Sweet.tv" };
        _db.Genres.Add(genre);
        _db.Platforms.Add(platform);

        _db.MediaItems.AddRange(
            new MediaItem { Title = "Джон Уік 1", ReleaseYear = 2014, WatchedOn = new DateOnly(2025, 1, 10), Genre = genre, Platform = platform },
            new MediaItem { Title = "Джон Уік 2", ReleaseYear = 2017, WatchedOn = new DateOnly(2025, 1, 20), Genre = genre, Platform = platform },
            new MediaItem { Title = "Джон Уік 3", ReleaseYear = 2019, WatchedOn = new DateOnly(2025, 2, 5), Genre = genre, Platform = platform }
        );
        await _db.SaveChangesAsync();

        var monthly = await SummaryCalculator.ByMonthAsync(_db.MediaItems);
        Assert.Equal(2, monthly.Count);
        Assert.Equal("01.2025", monthly[0].Name);
        Assert.Equal(2, monthly[0].Count);
        Assert.Equal("02.2025", monthly[1].Name);
        Assert.Equal(1, monthly[1].Count);
    }

    [Fact]
    public async Task SingleMediaItemReturnsOneRowWithCountOne()
    {
        var genre = new Genre { Name = "Трилер" };
        var platform = new Platform { Name = "Netflix" };
        _db.Genres.Add(genre);
        _db.Platforms.Add(platform);
        _db.MediaItems.Add(new MediaItem { Title = "Сім (Se7en)", ReleaseYear = 1995, DurationMinutes = 127, Rating = 8.6m, Genre = genre, Platform = platform });
        await _db.SaveChangesAsync();

        var result = await SummaryCalculator.ByGenreAsync(_db.MediaItems);
        var row = Assert.Single(result);
        Assert.Equal("Трилер", row.Name);
        Assert.Equal(1, row.Count);
        Assert.Equal(127, row.Total);
    }

    [Fact]
    public void CalculateBingeForecastReturnsValidEstimate()
    {
        var forecast = SummaryCalculator.CalculateBingeForecast(10, 120);
        Assert.Contains("10 стрічок", forecast);
        Assert.Contains("20.0 год.", forecast);
        Assert.Contains("10 дн.", forecast);
    }
}
