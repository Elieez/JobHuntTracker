using JobHuntTracker.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace JobHuntTracker.Context;

public class JobHuntDb : DbContext
{
    public DbSet<Application> Applications => Set<Application>();
    private readonly string _dbPath;

    public JobHuntDb()
    {
        var dir = Paths.AppDataDir();
        Directory.CreateDirectory(dir);
        _dbPath = Path.Combine(dir, "jobhunt.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={_dbPath};Cache=Shared");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var dateConv = new ValueConverter<DateOnly?, string?>(
            v => v.HasValue ? v.Value.ToString("yyyy-MM-dd") : null,
            v => string.IsNullOrWhiteSpace(v) ? null : DateOnly.Parse(v));

        modelBuilder.Entity<Application>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Company).HasMaxLength(128).IsRequired();
            e.Property(x => x.Role).HasMaxLength(128).IsRequired();
            e.Property(x => x.Location).HasMaxLength(64);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(16).IsRequired();
            e.Property(x => x.Date).HasConversion(dateConv);
            e.HasIndex(x => x.Status);
            e.HasIndex(x => x.Date);
        });
    }
}
