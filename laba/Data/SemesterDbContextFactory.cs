using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace laba.Data;

public class SemesterDbContextFactory : IDesignTimeDbContextFactory<SemesterDbContext>
{
    public SemesterDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("LABA_DB")
            ?? "Host=localhost;Database=laba;Username=postgres";
        var options = new DbContextOptionsBuilder<SemesterDbContext>()
            .UseNpgsql(connectionString).Options;
        return new SemesterDbContext(options);
    }
}
