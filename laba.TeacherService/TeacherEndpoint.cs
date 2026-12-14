using laba.Networking;
using laba.Models;

namespace laba.TeacherService;

public sealed class TeacherEndpoint(
    Subject subject,
    HistoryClient history,
    ResultPublisher publisher) : IDisposable
{
    private sealed class Session(Teacher teacher, Random random)
    {
        public Teacher Teacher { get; } = teacher;
        public Random Random { get; } = random;
        public Dictionary<int, (bool Attended, LessonResponse Response)> Days { get; } = new();
    }

    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly Dictionary<Guid, Session> _sessions = new();

    public async Task<LessonResponse> AskAsync(LessonRequest request, CancellationToken ct)
    {
        if (request.SessionId == Guid.Empty || request.Day is < 1 or > 100)
            throw new ArgumentException("Некорректный семестр или день.");

        await _gate.WaitAsync(ct);
        try
        {
            var yesterday = await history.ReadDayAsync(request.SessionId, request.Day - 1, ct);
            if (!yesterday.Complete)
                throw new InvalidOperationException("Вчерашний день ещё не полностью записан.");

            if (!_sessions.TryGetValue(request.SessionId, out var session))
            {
                var random = new Random();
                session = new Session(new Teacher(subject, TeacherRule.CreateRandom(random)), random);
                _sessions.Add(request.SessionId, session);
            }

            if (!session.Days.TryGetValue(request.Day, out var cached))
            {
                if (request.Day != session.Days.Count + 1 ||
                    session.Days.Values.Any(day => day.Response.Expelled))
                    throw new InvalidOperationException("Нарушен порядок дней или студент уже отчислен.");

                var asked = session.Teacher.DecideAsk(yesterday.GetQuestions(), session.Random);
                cached = (request.Attended,
                    new LessonResponse(subject, request.Day, asked, !request.Attended && asked));
                session.Days.Add(request.Day, cached);
            }
            else if (cached.Attended != request.Attended)
            {
                throw new InvalidOperationException("Решение для этого занятия уже принято.");
            }

            await publisher.SendAsync(new LessonEvent(
                request.SessionId, request.Day, subject, cached.Response.Asked), ct);
            return cached.Response;
        }
        finally
        {
            _gate.Release();
        }
    }

    public void Dispose() => _gate.Dispose();
}
