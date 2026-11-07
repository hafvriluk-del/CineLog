using Microsoft.EntityFrameworkCore;
using CineLog.Models;

namespace CineLog.Data;

public class CineLogContext : DbContext
{
    public CineLogContext(DbContextOptions<CineLogContext> options) : base(options) { }

    public DbSet<MediaItem> MediaItems => Set<MediaItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Перетворення decimal на double для збереження в SQLite
        b.Entity<MediaItem>().Property(x => x.Rating).HasConversion<double>();
    }
}
