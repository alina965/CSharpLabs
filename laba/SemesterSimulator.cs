namespace laba;

public class SemesterResult
{
    public int TotalPleasure { get; init; }
    public double AveragePleasurePerDay { get; init; }
    public bool Expelled { get; set; }
}

public class SemesterSimulator
{
    private static readonly Subject[] Subjects = Enum.GetValues<Subject>();
    private readonly SimulationOptions _options;

    public SemesterSimulator(SimulationOptions options)
    {
        _options = options;
    }

    public SemesterResult Run(IStrategy strategy, Random rng)
    {
        var teachers = CreateTeachers(rng);
        var yesterdayAsked = new bool[Subjects.Length];
        var history = new StudentHistory(_options.Days);
        var pleasure = 0;

        for (var day = 1; day <= _options.Days; day++)
        {
            var result = RunDay(day, strategy, history, teachers, yesterdayAsked, rng);
            if (result.Expelled)
                return CreateResult(0, true);

            pleasure += result.Pleasure;
            yesterdayAsked = result.Asked;
        }

        return CreateResult(pleasure, false);
    }

    private static (bool Expelled, int Pleasure, bool[] Asked) RunDay(
        int day,
        IStrategy strategy,
        StudentHistory history,
        Teacher[] teachers,
        bool[] yesterdayAsked,
        Random rng)
    {
        var attend = strategy.DecideDay(day, history);
        var todayAsked = new bool[Subjects.Length];
        var pleasure = 0;

        foreach (var subject in Subjects)
        {
            var index = (int)subject;
            var asked = teachers[index].DecideAsk(yesterdayAsked, rng);
            var went = attend[index];
            todayAsked[index] = asked;
            if (!went && asked)
                return (true, 0, todayAsked);
            if (!went)
                pleasure++;

            history.Record(day, subject, went, went ? asked : null);
        }

        return (false, pleasure + 1, todayAsked);
    }

    private SemesterResult CreateResult(int pleasure, bool expelled) => new()
    {
        TotalPleasure = pleasure,
        AveragePleasurePerDay = (double)pleasure / _options.Days,
        Expelled = expelled
    };

    private static Teacher[] CreateTeachers(Random rng) =>
        Subjects.Select(subject => new Teacher(subject, TeacherRule.CreateRandom(rng))).ToArray();
}
