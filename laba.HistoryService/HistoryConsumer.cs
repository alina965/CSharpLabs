using System.Text.Json;
using laba.Networking;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace laba.HistoryService;

public sealed class HistoryConsumer(
    HistoryStore store,
    IConfiguration configuration,
    ILogger<HistoryConsumer> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var uri = configuration["RABBITMQ_URI"]
            ?? throw new InvalidOperationException("Задай RABBITMQ_URI.");

        await using var connection = await RabbitEndpoint.ConnectAsync(uri, stoppingToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);
        await RabbitEndpoint.DeclareAsync(channel, stoppingToken);
        await channel.BasicQosAsync(0, 1, false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += async (_, delivery) =>
        {
            try
            {
                var lesson = JsonSerializer.Deserialize<LessonEvent>(delivery.Body.Span)
                    ?? throw new ArgumentException("Пустое сообщение.");
                lesson.Validate();
                await store.SaveAsync(lesson, stoppingToken);
                await channel.BasicAckAsync(delivery.DeliveryTag, false, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
            }
            catch (Exception error) when (error is JsonException or ArgumentException or InvalidOperationException)
            {
                logger.LogError(error, "Некорректное сообщение истории отклонено");
                await channel.BasicRejectAsync(delivery.DeliveryTag, false, stoppingToken);
            }
            catch (Exception error)
            {
                logger.LogError(error, "Не удалось сохранить историю; сообщение будет повторено");
                await Task.Delay(250, stoppingToken);
                await channel.BasicNackAsync(delivery.DeliveryTag, false, true, stoppingToken);
            }
        };
        await channel.BasicConsumeAsync(RabbitEndpoint.Queue, false, consumer, stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}
