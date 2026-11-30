using System.Net.Http.Json;

namespace laba.Networking;

public sealed class HistoryClient(HttpClient http)
{
    public async Task<HistoryDay> ReadDayAsync(Guid sessionId, int day, CancellationToken ct)
    {
        return await http.GetFromJsonAsync<HistoryDay>($"sessions/{sessionId}/days/{day}", ct)
            ?? throw new InvalidOperationException("Пустой ответ сервиса истории.");
    }

    public async Task SaveAsync(LessonEvent lesson, CancellationToken ct)
    {
        using var response = await http.PostAsJsonAsync("lessons", lesson, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task WaitForDayAsync(Guid sessionId, int day, TimeSpan timeout, CancellationToken ct)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(timeout);
        try
        {
            while (!(await ReadDayAsync(sessionId, day, deadline.Token)).Complete)
                await Task.Delay(100, deadline.Token);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new TimeoutException($"За день {day} не получены результаты всех шести предметов.");
        }
    }
}
