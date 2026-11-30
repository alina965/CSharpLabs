using System.Net.Http.Json;

namespace laba.Networking;

public sealed class HistoryClient(HttpClient http)
{
    public async Task<HistoryDay> ReadDayAsync(Guid sessionId, int day, CancellationToken ct)
    {
        return await http.GetFromJsonAsync<HistoryDay>($"sessions/{sessionId}/days/{day}", ct)
            ?? throw new InvalidOperationException("Пустой ответ сервиса истории.");
    }

    public async Task WaitForDayAsync(Guid sessionId, int day, CancellationToken ct)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(TimeSpan.FromSeconds(30));
        try
        {
            while (!(await ReadDayAsync(sessionId, day, deadline.Token)).Complete)
                await Task.Delay(100, deadline.Token);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new TimeoutException($"История дня {day} не получила все шесть результатов.");
        }
    }
}
