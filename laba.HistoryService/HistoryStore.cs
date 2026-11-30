using laba.Networking;
using laba.Models;

namespace laba.HistoryService;

public sealed class HistoryStore
{
    private readonly object _gate = new();
    private readonly Dictionary<(Guid Session, int Day, Subject Subject), bool> _lessons = new();

    public Task SaveAsync(LessonEvent lesson, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        lesson.Validate();
        lock (_gate)
        {
            var key = (lesson.SessionId, lesson.Day, lesson.Subject);
            if (_lessons.TryGetValue(key, out var asked) && asked != lesson.Asked)
                throw new InvalidOperationException("Результат занятия уже записан и отличается.");
            _lessons[key] = lesson.Asked;
        }
        return Task.CompletedTask;
    }

    public Task<HistoryDay> ReadAsync(Guid sessionId, int day, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        if (day == 0)
            return Task.FromResult(new HistoryDay(0, Enumerable.Repeat<bool?>(false, 6).ToArray()));

        var asked = new bool?[6];
        lock (_gate)
        {
            foreach (var subject in Enum.GetValues<Subject>())
                if (_lessons.TryGetValue((sessionId, day, subject), out var value))
                    asked[(int)subject] = value;
        }
        return Task.FromResult(new HistoryDay(day, asked));
    }
}
