namespace laba;

public class Program
{
    public static void Main()
    {
        var strategy = new AlwaysAttendStrategy();
        var simulator = new SemesterSimulator(LoadOptions());
        var rng = new Random();

        var result = simulator.Run(strategy, rng);

        Console.WriteLine("Общее удовольствие: " + result.TotalPleasure);
        Console.WriteLine("Среднее удовольствие в день: " + result.AveragePleasurePerDay);
    }

    private static SimulationOptions LoadOptions()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var json = File.ReadAllText(path);
        return System.Text.Json.JsonSerializer.Deserialize<SimulationOptions>(json)
            ?? throw new InvalidOperationException("Не удалось прочитать настройки симуляции.");
    }
}
