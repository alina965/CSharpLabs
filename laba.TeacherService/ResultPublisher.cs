using laba.Networking;

namespace laba.TeacherService;

public sealed class ResultPublisher(HistoryClient history)
{
    public Task SendAsync(LessonEvent lesson, CancellationToken ct) => history.SaveAsync(lesson, ct);
}
