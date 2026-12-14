using System.Text.Json;
using laba.Networking;
using RabbitMQ.Client;

namespace laba.TeacherService;

public sealed class ResultPublisher(IConfiguration configuration) : IAsyncDisposable
{
    private readonly string _uri = configuration["RABBITMQ_URI"]
        ?? throw new InvalidOperationException("Задай RABBITMQ_URI.");
    private IConnection? _connection;
    private IChannel? _channel;

    public async Task SendAsync(LessonEvent lesson, CancellationToken ct)
    {
        if (_channel is null)
        {
            _connection = await RabbitEndpoint.ConnectAsync(_uri, ct);
            _channel = await _connection.CreateChannelAsync(new CreateChannelOptions(true, true), ct);
            await RabbitEndpoint.DeclareAsync(_channel, ct);
        }

        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json",
            MessageId = $"{lesson.SessionId}/{lesson.Day}/{(int)lesson.Subject}"
        };
        await _channel.BasicPublishAsync("", RabbitEndpoint.Queue, true,
            properties, JsonSerializer.SerializeToUtf8Bytes(lesson), ct);
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null)
            await _channel.DisposeAsync();
        if (_connection is not null)
            await _connection.DisposeAsync();
    }
}
