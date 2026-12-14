using laba.Data;
using laba.Models;
using laba.Strategies;

namespace laba.Simulation;

public interface ISimulationEngine
{
    DayResult Step();
    void Reset();
}

public class SimulationEngine : ISimulationEngine
{
    private static readonly int SubjectCount = Enum.GetValues<Subject>().Length;

    private readonly IStrategy _strategy;
    private readonly Random _rng;

    private Teacher[] _teachers = [];
    private bool[] _yesterdayAsked = [];
    private StudentHistory _history = new();
    private int _currentDay;
    private int _totalPleasure;
    private DayResult? _expulsionResult;

    public SimulationEngine(IStrategy strategy) : this(strategy, new ReplayRandom(Random.Shared.Next())) { }

    public SimulationEngine(IStrategy strategy, Random rng, Teacher[]? teachers = null)
    {
        _strategy = strategy;
        _rng = rng;
        Reset(teachers);
    }

    public void Reset()
    {
        Reset(null);
    }

    private void Reset(Teacher[]? teachers)
    {
        if (teachers is not null && teachers.Length != SubjectCount)
        {
            throw new ArgumentException("Нужно шесть преподавателей.", nameof(teachers));
        }

        _teachers = teachers is null ? CreateTeachers(_rng) : (Teacher[])teachers.Clone();
        _yesterdayAsked = new bool[SubjectCount];
        _history = new StudentHistory();
        _currentDay = 0;
        _totalPleasure = 0;
        _expulsionResult = null;
    }

    public DayResult Step()
    {
        if (_expulsionResult is not null) return _expulsionResult;

        var attend = _strategy.DecideDay(_currentDay + 1, _history);
        if (attend is null || attend.Length != SubjectCount)
            throw new InvalidOperationException("Стратегия должна вернуть шесть решений.");
        _currentDay++;
        var todayAsked = new bool[SubjectCount];

        for (var i = 0; i < SubjectCount; i++)
        {
            var subject = (Subject)i;
            var asked = _teachers[i].DecideAsk(_yesterdayAsked, _rng);
            todayAsked[i] = asked;

            var went = attend[i];

            if (!went && asked)
            {
                _totalPleasure = 0;
                _history.Record(_currentDay, subject, false, null);
                return _expulsionResult = new DayResult
                {
                    Day = _currentDay,
                    TotalPleasure = 0,
                    AveragePleasurePerDay = 0,
                    Expelled = true
                };
            }

            if (!went)
            {
                _totalPleasure++;
            }

            bool? seenAsk = went ? asked : null;
            _history.Record(_currentDay, subject, went, seenAsk);
        }

        _totalPleasure++;
        _yesterdayAsked = todayAsked;

        return new DayResult
        {
            Day = _currentDay,
            TotalPleasure = _totalPleasure,
            AveragePleasurePerDay = (double)_totalPleasure / _currentDay,
            Expelled = false
        };
    }

    private static Teacher[] CreateTeachers(Random rng)
    {
        var teachers = new Teacher[SubjectCount];
        for (var i = 0; i < SubjectCount; i++)
        {
            teachers[i] = new Teacher((Subject)i, TeacherRule.CreateRandom(rng));
        }
        return teachers;
    }

    public SemesterState Export()
    {
        if (_rng is not ReplayRandom random)
        {
            throw new InvalidOperationException("Для сохранения нужен ReplayRandom.");
        }
        
        return new SemesterState(
            Day: _currentDay,
            TotalPleasure: _totalPleasure,
            Expelled: _expulsionResult is not null,
            Teachers: _teachers.Select(teacher => new TeacherState(
                teacher.Subject,
                teacher.Rule.Kind,
                teacher.Rule.A,
                teacher.Rule.B)).ToArray(),
            YesterdayAsked: (bool[])_yesterdayAsked.Clone(),
            History: _history.Export(),
            RandomSeed: random.Seed,
            RandomDraws: random.Draws);
    }

    private SimulationEngine(IStrategy strategy, SemesterState state)
    {
        _strategy = strategy;
        
        _rng = new ReplayRandom(state.RandomSeed,  state.RandomDraws);
        
        _teachers = state.Teachers.Select(teacher => new Teacher(
            teacher.Subject,
            new TeacherRule(
                teacher.Kind,
                teacher.A,
                teacher.B)))
            .ToArray();
        
        _yesterdayAsked = (bool[])state.YesterdayAsked.Clone();
        _history = StudentHistory.Restore(state.History);
        
        _currentDay = state.Day;
        _totalPleasure = state.TotalPleasure;
        
        _expulsionResult = state.Expelled ? new DayResult()
            {
                Day = state.Day,
                TotalPleasure = 0,
                AveragePleasurePerDay = 0,
                Expelled = true
            }
            : null;
    }

    public static SimulationEngine Restore(
        IStrategy strategy,
        SemesterState semesterState)
    {
        if (semesterState.Day < 0)
        {
            throw new ArgumentException(
                "Невозможно восстановить семестр: номер дня отрицательный.",
                nameof(semesterState));
        }
        
        return new SimulationEngine(strategy, semesterState);
    }
}
