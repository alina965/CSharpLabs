using System.Net.Http.Json;
using laba;
using laba.Networking;

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, key) =>
{
    key.Cancel = true;
    cancellation.Cancel();
};

try
{
    const int days = 100;
    var historyUrl = Environment.GetEnvironmentVariable("HISTORY_URL") ?? "http://localhost:5080/";
    var teacherUrls = (Environment.GetEnvironmentVariable("TEACHER_URLS")
        ?? string.Join(',', Enumerable.Range(5100, 6).Select(port => $"http://localhost:{port}/")))
        .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
    if (teacherUrls.Length != 6)
        throw new ArgumentException("Нужно шесть TEACHER_URLS в порядке Subject.");

    using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
    using var historyHttp = new HttpClient { BaseAddress = new Uri(historyUrl) };
    var historyClient = new HistoryClient(historyHttp);
    var sessionId = Guid.NewGuid();
    var history = new StudentHistory();
    IStrategy strategy = new AlwaysAttendStrategy();
    var totalPleasure = 0;

    Console.WriteLine($"Семестр: {sessionId}");
    for (var day = 1; day <= days; day++)
    {
        await historyClient.WaitForDayAsync(sessionId, day - 1,
            TimeSpan.FromSeconds(30), cancellation.Token);
        var attend = strategy.DecideDay(day, history);
        if (attend is null || attend.Length != 6)
            throw new InvalidOperationException("Стратегия должна вернуть шесть решений.");

        foreach (var subject in Enum.GetValues<Subject>())
        {
            var attended = attend[(int)subject];
            using var response = await http.PostAsJsonAsync(
                new Uri(new Uri(teacherUrls[(int)subject]), "lesson"),
                new LessonRequest(sessionId, day, attended), cancellation.Token);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<LessonResponse>(cancellation.Token)
                ?? throw new InvalidOperationException("Пустой ответ преподавателя.");
            if (result.Subject != subject || result.Day != day || result.Expelled != (!attended && result.Asked))
                throw new InvalidOperationException("Некорректный ответ преподавателя.");

            history.Record(day, subject, attended, attended ? result.Asked : null);
            if (result.Expelled)
            {
                Console.WriteLine($"День {day}: студент отчислен. Общее удовольствие: 0. Среднее: 0.");
                return;
            }
            if (!attended)
                totalPleasure++;
        }

        await historyClient.WaitForDayAsync(sessionId, day,
            TimeSpan.FromSeconds(30), cancellation.Token);
        totalPleasure++;
        Console.WriteLine($"День {day}: удовольствие {totalPleasure}, среднее {(double)totalPleasure / day:F2}");
    }
}
catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
{
    Console.WriteLine("Выполнение остановлено.");
}
catch (Exception error)
{
    Console.Error.WriteLine(error.Message);
    Environment.ExitCode = 1;
}
