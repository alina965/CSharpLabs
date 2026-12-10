using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace laba;

public class SemesterWorker(
    ISimulationEngine engine, 
    IHostApplicationLifetime lifetime, 
    ILogger<SemesterWorker> logger, SimulationOptions options) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Симуляция запущена. Нажмите любую клавишу для прерывания...");

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));

        while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
        {
            var result = engine.Step();

            Console.WriteLine($"[День {result.Day:D3}] Общее удовольствие: {result.TotalPleasure} | Среднее в день: {result.AveragePleasurePerDay:F2}");

            if (result.Expelled)
            {
                Console.WriteLine("\n!!! Студент попался и был отчислен !!! Приложение останавливается.");
                lifetime.StopApplication();
                break;
            }

            if (result.Day < options.Days) continue;
            Console.WriteLine("\nСеместр успешно завершён!");
            lifetime.StopApplication();
            break;
        }
    }
}
