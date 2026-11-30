using laba.Models;
using laba.Simulation;
using laba.Strategies;

namespace laba.Tests.Unit;

public class StrategyTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void AlwaysAttend_AttendsAllSubjectsForAnyHistory(int historyKind)
    {
        var history = new StudentHistory();
        if (historyKind != 0)
        {
            for (var day = 1; day <= 5; day++)
                foreach (var subject in Enum.GetValues<Subject>())
                {
                    var asked = historyKind == 1 ||
                                (historyKind == 3 && (day + (int)subject) % 2 == 0);
                    history.Record(day, subject, true, asked);
                }
        }

        var strategy = new AlwaysAttendStrategy();
        foreach (var day in new[] { 6, 50, 100 })
        {
            var decision = strategy.DecideDay(day, history);
            Assert.Equal(6, decision.Length);
            foreach (var subject in Enum.GetValues<Subject>())
                Assert.True(decision[(int)subject]);
        }
    }

    [Fact]
    public void AlwaysAttend_EmptyHistoryOnFirstDay_AttendsAllSubjects()
    {
        var decision = new AlwaysAttendStrategy().DecideDay(1, new StudentHistory());
        Assert.Equal(6, decision.Length);
        Assert.All(decision, attended => Assert.True(attended));
    }

    [Fact]
    public void AlwaysAttend_ChangingOneSubjectDoesNotChangeOtherDecisions()
    {
        var strategy = new AlwaysAttendStrategy();
        var baseline = strategy.DecideDay(2, new StudentHistory());

        foreach (var changedSubject in Enum.GetValues<Subject>())
        {
            var history = new StudentHistory();
            history.Record(1, changedSubject, true, true);

            var decision = strategy.DecideDay(2, history);
            Assert.Equal(baseline, decision);
        }
    }
}
