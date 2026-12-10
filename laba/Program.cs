using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace laba;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = Host.CreateDefaultBuilder(args)
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddConsole();
                logging.SetMinimumLevel(LogLevel.Warning);
            })
            .ConfigureServices((context, services) =>
            {
				services.AddSingleton<SimulationOptions>(LoadOptions());

                services.AddSingleton<IStrategy, AlwaysAttendStrategy>();
                services.AddSingleton<ISimulationEngine, SimulationEngine>();

                services.AddHostedService<SemesterWorker>();
                services.AddHostedService<KeyboardListenerService>();
            });

        var host = builder.Build();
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
