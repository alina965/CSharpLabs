using laba.Models;

namespace laba.Networking;

public record LessonRequest(Guid SessionId, int Day, bool Attended);

public record LessonResponse(Subject Subject, int Day, bool Asked, bool Expelled);

public record LessonEvent(Guid SessionId, int Day, Subject Subject, bool Asked)
{
    public void Validate()
    {
        if (SessionId == Guid.Empty || Day is < 1 or > 100 || !Enum.IsDefined(Subject))
            throw new ArgumentException("Некорректный результат занятия.");
    }
}

public record HistoryDay(int Day, bool?[] Asked)
{
    public bool Complete => Asked.Length == 6 && Asked.All(value => value.HasValue);

    public bool[] GetQuestions()
    {
        if (!Complete)
            throw new InvalidOperationException("История дня ещё не полная.");
        return Asked.Select(value => value!.Value).ToArray();
    }
}
