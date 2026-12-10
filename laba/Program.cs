using laba.Models;
using laba.Services;
using laba.Simulation;
using laba.Strategies;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace laba;

public class Program
{
    public static async Task Main(string[] args)
    {
        if (args.Length > 0 && (args[0] == "--db-new" || args[0] == "--db-resume"))
        {
            await DbMode.RunAsync(args);
            return;
        }
        
        if (args.Contains("--console"))
        {
            var options = LoadOptions();
            var engine = new SimulationEngine(new AlwaysAttendStrategy());
            DayResult result = null!;
            for (var day = 0; day < options.Days; day++)
            {
                result = engine.Step();
                if (result.Expelled) break;
            }
            Console.WriteLine($"Дней: {result.Day}. Общее удовольствие: {result.TotalPleasure}. Среднее в день: {result.AveragePleasurePerDay:F2}. Отчислен: {result.Expelled}");
            return;
        }
        var builder = Host.CreateDefaultBuilder(args)
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Warning);
            })
            .ConfigureServices((context, services) =>
            {
                services.AddSingleton<IStrategy, AlwaysAttendStrategy>();

                services.AddSingleton<ISimulationEngine, SimulationEngine>();

                services.AddHostedService<SemesterWorker>();
                services.AddHostedService<KeyboardListenerService>();
            });

        using var host = builder.Build();
        await host.RunAsync();
    }

    private static SimulationOptions LoadOptions()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var json = File.ReadAllText(path);
        return System.Text.Json.JsonSerializer.Deserialize<SimulationOptions>(json)
            ?? throw new InvalidOperationException("Не удалось прочитать настройки симуляции.");
    }
}
