using Microsoft.EntityFrameworkCore;

namespace laba.Data;

public class SemesterDbContext(DbContextOptions<SemesterDbContext> options) : DbContext(options)
{
    public DbSet<SemesterSnapshot> Snapshots => Set<SemesterSnapshot>();
}
