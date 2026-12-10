namespace laba;

public class StudentHistory : IReadOnlyStudentHistory
{
    private readonly bool[,] _attended;
    private readonly bool?[,] _wasAsked;

    public StudentHistory(int days)
    {
        var subjectCount = Enum.GetValues<Subject>().Length;
        _attended = new bool[days + 1, subjectCount];
        _wasAsked = new bool?[days + 1, subjectCount];
    }

    public void Record(int day, Subject subject, bool attended, bool? wasAsked)
    {
        _attended[day, (int)subject] = attended;
        _wasAsked[day, (int)subject] = wasAsked;
    }
    
    public bool Attended(int day, Subject subject)
    {
        return _attended[day, (int)subject];
    }

    public bool? WasAsked(int day, Subject subject)
    {
        return _wasAsked[day, (int)subject];
    }
    
    public void Clear()
    {
        Array.Clear(_attended);
        Array.Clear(_wasAsked);
    }
}
