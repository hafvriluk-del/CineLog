namespace CineLog.Api;

public record MediaItemDto(
    int Id,
    string Title,
    string Type,
    int ReleaseYear,
    int DurationMinutes,
    decimal Rating,
    string? Genre,
    string? Platform,
    string? WatchedOn
);
