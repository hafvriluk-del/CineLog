using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Scalar.AspNetCore;
using CineLog.Components;
using CineLog.Data;
using CineLog.Models;
using CineLog.Services;
using CineLog.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents();

// Зчитування рядка підключення з налаштувань appsettings.json (ЛР 13)
var connectionString = builder.Configuration.GetConnectionString("Default") ?? "Data Source=cinelog.db";
builder.Services.AddDbContextFactory<CineLogContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddQuickGridEntityFrameworkAdapter();
builder.Services.AddOpenApi();

var app = builder.Build();

// Автоматичне застосування міграцій при старті (ЛР 13)
using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<CineLogContext>>();
    await using var db = await factory.CreateDbContextAsync();
    await db.Database.MigrateAsync();
    await DbInitializer.SeedAsync(db);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>();

var api = app.MapGroup("/api");

api.MapGet("/media", async Task<Ok<List<MediaItemDto>>> (IDbContextFactory<CineLogContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    var list = await db.MediaItems
        .Include(m => m.Genre)
        .Include(m => m.Platform)
        .Select(m => new MediaItemDto(
            m.Id,
            m.Title,
            m.Type.ToString(),
            m.ReleaseYear,
            m.DurationMinutes,
            m.Rating,
            m.Genre != null ? m.Genre.Name : null,
            m.Platform != null ? m.Platform.Name : null,
            m.WatchedOn.HasValue ? m.WatchedOn.Value.ToString("yyyy-MM-dd") : null))
        .ToListAsync();
    return TypedResults.Ok(list);
});

api.MapGet("/media/{id:int}", async Task<Results<Ok<MediaItemDto>, NotFound>> (int id, IDbContextFactory<CineLogContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    var m = await db.MediaItems
        .Include(x => x.Genre)
        .Include(x => x.Platform)
        .Where(x => x.Id == id)
        .Select(x => new MediaItemDto(
            x.Id,
            x.Title,
            x.Type.ToString(),
            x.ReleaseYear,
            x.DurationMinutes,
            x.Rating,
            x.Genre != null ? x.Genre.Name : null,
            x.Platform != null ? x.Platform.Name : null,
            x.WatchedOn.HasValue ? x.WatchedOn.Value.ToString("yyyy-MM-dd") : null))
        .FirstOrDefaultAsync();

    return m is not null ? TypedResults.Ok(m) : TypedResults.NotFound();
});

api.MapGet("/summary", async Task<Ok<List<SummaryRow>>> (IDbContextFactory<CineLogContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    var summary = await SummaryCalculator.ByGenreAsync(db.MediaItems);
    return TypedResults.Ok(summary);
});

api.MapGet("/export/csv", async (IDbContextFactory<CineLogContext> f) =>
{
    await using var db = await f.CreateDbContextAsync();
    var list = await db.MediaItems.Include(x => x.Genre).Include(x => x.Platform).ToListAsync();
    var csv = SummaryCalculator.GenerateCsv(list);
    return Results.File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", "CineLog_Export.csv");
});

app.Run();
