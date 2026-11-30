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

}
