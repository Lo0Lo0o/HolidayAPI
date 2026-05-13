using HolidayAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace HolidayAPI.Infrastructure.Data;
public class HolidayDbContext : DbContext
{
    public HolidayDbContext(DbContextOptions<HolidayDbContext> options) : base(options)
    {
    }

    public DbSet<Holiday> Holidays { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        
        optionsBuilder.ConfigureWarnings(w => 
            w.Ignore(RelationalEventId.PendingModelChangesWarning));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Holiday entity
        modelBuilder.Entity<Holiday>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

            entity.Property(e => e.Date).IsRequired();

            entity.Property(e => e.LocalName)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.CountryCode)
                .IsRequired()
                .HasMaxLength(2)
                .IsFixedLength();

            entity.Property(e => e.Fixed).IsRequired();

            entity.Property(e => e.Global).IsRequired();

            entity.Property(e => e.Counties).HasMaxLength(500);

            entity.Property(e => e.LaunchYear);

            entity.Property(e => e.Types)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.DayOfWeek).IsRequired();

            entity.Property(e => e.LastSyncedAt).IsRequired();

            // indexes for common queries
            entity.HasIndex(e => new { e.CountryCode, e.Date }).IsUnique();

            entity.HasIndex(e => e.CountryCode);

            entity.HasIndex(e => e.Date);

            entity.HasIndex(e => new { e.CountryCode, e.Global });
        });
    }
}
