using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace laba.Data;

public class SemesterRepository(IDbContextFactory<SemesterDbContext> contextFactory)
{
    public async Task InitializeAsync(CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await db.Database.MigrateAsync(ct);
    }

    public async Task SaveAsync(Guid sessionId, SemesterState state, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        db.Snapshots.Add(new SemesterSnapshot
        {
            SessionId = sessionId,
            Day = state.Day,
            State = JsonSerializer.Serialize(state)
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task<SemesterState> LoadAsync(Guid sessionId, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        var snapshot = await db.Snapshots.AsNoTracking()
            .Where(s => s.SessionId == sessionId)
            .OrderByDescending(s => s.Day)
            .FirstOrDefaultAsync(ct)
            ?? throw new InvalidOperationException($"Семестр {sessionId} не найден.");

        return JsonSerializer.Deserialize<SemesterState>(snapshot.State)
            ?? throw new InvalidOperationException("Не удалось прочитать состояние семестра.");
    }

    public async Task DeleteAsync(Guid sessionId, CancellationToken ct = default)
    {
        await using var db = await contextFactory.CreateDbContextAsync(ct);
        await db.Snapshots.Where(s => s.SessionId == sessionId).ExecuteDeleteAsync(ct);
    }
}
