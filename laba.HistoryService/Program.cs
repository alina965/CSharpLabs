using laba;
using laba.HistoryService;
using laba.Networking;

var builder = WebApplication.CreateBuilder(args);
var transport = builder.Configuration["HISTORY_TRANSPORT"] ?? "http";
if (transport is not ("http" or "queue"))
    throw new InvalidOperationException("HISTORY_TRANSPORT должен быть http или queue.");

builder.Services.AddSingleton<HistoryStore>();
if (transport == "queue")
    builder.Services.AddHostedService<HistoryConsumer>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok());
app.MapGet("/sessions/{sessionId:guid}/days/{day:int}",
    async (Guid sessionId, int day, HistoryStore store, CancellationToken ct) =>
    {
        if (sessionId == Guid.Empty || day is < 0 or > 100)
            return Results.BadRequest();
        return Results.Ok(await store.ReadAsync(sessionId, day, ct));
    });
app.MapGet("/sessions/{sessionId:guid}/yesterday/{day:int}/{subject:int}",
    async (Guid sessionId, int day, int subject, HistoryStore store, CancellationToken ct) =>
    {
        if (sessionId == Guid.Empty || day is < 1 or > 100 || !Enum.IsDefined((Subject)subject))
            return Results.BadRequest();
        var yesterday = await store.ReadAsync(sessionId, day - 1, ct);
        return yesterday.Complete
            ? Results.Ok(new { asked = yesterday.Asked[subject] })
            : Results.Conflict(new { error = "Вчерашний день ещё не полностью записан." });
    });
if (transport == "http")
{
    app.MapPost("/lessons", async (LessonEvent lesson, HistoryStore store, CancellationToken ct) =>
    {
        try
        {
            await store.SaveAsync(lesson, ct);
            return Results.Ok();
        }
        catch (ArgumentException error)
        {
            return Results.BadRequest(new { error = error.Message });
        }
        catch (InvalidOperationException error)
        {
            return Results.Conflict(new { error = error.Message });
        }
    });
}

await app.RunAsync();
