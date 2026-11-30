using RabbitMQ.Client;

namespace laba.Networking;

public static class RabbitEndpoint
{
    public const string Queue = "laba.lesson-results.v1";

    public static async Task<IConnection> ConnectAsync(string uri, CancellationToken ct)
    {
        var factory = new ConnectionFactory { Uri = new Uri(uri), AutomaticRecoveryEnabled = true };
        return await factory.CreateConnectionAsync(ct);
    }

    public static async Task DeclareAsync(IChannel channel, CancellationToken ct)
    {
        await channel.QueueDeclareAsync(Queue, durable: true, exclusive: false,
            autoDelete: false, cancellationToken: ct);
    }
}
