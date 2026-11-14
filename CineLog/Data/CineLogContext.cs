using Microsoft.EntityFrameworkCore;
using CineLog.Models;

namespace CineLog.Data;

public class CineLogContext : DbContext
{
    public CineLogContext(DbContextOptions<CineLogContext> options) : base(options) { }

    public DbSet<MediaItem> MediaItems => Set<MediaItem>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<MediaItem>().Property(x => x.Rating).HasConversion<double>();

        // Унікальний індекс за назвою та роком (ЛР 6)
        b.Entity<MediaItem>()
            .HasIndex(x => new { x.Title, x.ReleaseYear })
            .IsUnique();
    }
}
