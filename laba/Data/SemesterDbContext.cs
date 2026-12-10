using Microsoft.EntityFrameworkCore;

namespace laba.Data;

public class SemesterDbContext(DbContextOptions<SemesterDbContext> options) : DbContext(options)
{
    public DbSet<SemesterSnapshot> Snapshots => Set<SemesterSnapshot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var snapshot = modelBuilder.Entity<SemesterSnapshot>();
        snapshot.ToTable("semester_snapshots", table =>
            table.HasCheckConstraint("CK_semester_snapshots_day", "day >= 0"));
        snapshot.HasKey(s => new { s.SessionId, s.Day });
        snapshot.Property(s => s.SessionId).HasColumnName("session_id");
        snapshot.Property(s => s.Day).HasColumnName("day");
        snapshot.Property(s => s.State).HasColumnName("state").HasColumnType("jsonb").IsRequired();
        snapshot.Property(s => s.SavedAt).HasColumnName("saved_at").HasDefaultValueSql("now()");
    }
}
