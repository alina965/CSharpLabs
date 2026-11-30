using laba;
using laba.Networking;
using laba.TeacherService;

var builder = WebApplication.CreateBuilder(args);
if (!Enum.TryParse<Subject>(builder.Configuration["SUBJECT"], out var subject) || !Enum.IsDefined(subject))
    throw new InvalidOperationException("Задай SUBJECT: Calculus, LinearAlgebra, DiscreteMathematics, Programming, Physics или English.");
var transport = builder.Configuration["HISTORY_TRANSPORT"] ?? "http";
if (transport is not ("http" or "queue"))
    throw new InvalidOperationException("HISTORY_TRANSPORT должен быть http или queue.");
var historyUrl = builder.Configuration["HISTORY_URL"] ?? "http://localhost:5080/";

builder.Services.AddHttpClient<HistoryClient>(http => http.BaseAddress = new Uri(historyUrl));
builder.Services.AddSingleton<ResultPublisher>();
builder.Services.AddSingleton(provider => new TeacherEndpoint(subject,
    provider.GetRequiredService<HistoryClient>(), provider.GetRequiredService<ResultPublisher>()));

var app = builder.Build();
app.MapGet("/health", () => Results.Ok(new { subject }));
app.MapPost("/lesson", async (LessonRequest request, TeacherEndpoint teacher, CancellationToken ct) =>
{
    try
    {
        return Results.Ok(await teacher.AskAsync(request, ct));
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
await app.RunAsync();
