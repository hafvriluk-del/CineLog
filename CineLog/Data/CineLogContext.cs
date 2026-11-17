using Microsoft.EntityFrameworkCore;
using CineLog.Models;

namespace CineLog.Data;

public class CineLogContext : DbContext
{
    public CineLogContext(DbContextOptions<CineLogContext> options) : base(options) { }

    public DbSet<MediaItem> MediaItems => Set<MediaItem>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Platform> Platforms => Set<Platform>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<MediaItem>().Property(x => x.Rating).HasConversion<double>();

        b.Entity<MediaItem>()
            .HasIndex(x => new { x.Title, x.ReleaseYear })
            .IsUnique();

        b.Entity<MediaItem>()
            .HasOne(x => x.Genre)
            .WithMany()
            .HasForeignKey(x => x.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

        b.Entity<MediaItem>()
            .HasOne(x => x.Platform)
            .WithMany()
            .HasForeignKey(x => x.PlatformId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
