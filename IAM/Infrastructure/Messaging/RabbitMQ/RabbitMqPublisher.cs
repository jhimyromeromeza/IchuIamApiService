using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace IamServiceApi.IAM.Infrastructure.Messaging.RabbitMQ;

public class RabbitMqPublisher
{
    private readonly ConnectionFactory _factory;

    public RabbitMqPublisher(IConfiguration configuration)
    {
        var rabbitUri = configuration["RabbitMQ:Uri"];

        if (string.IsNullOrWhiteSpace(rabbitUri))
            throw new InvalidOperationException(
                "RabbitMQ:Uri no está configurado.");

        _factory = new ConnectionFactory
        {
            Uri = new Uri(rabbitUri)
        };
    }

    public async Task PublishAsync<T>(
        string queueName,
        T message)
    {
        await using var connection =
            await _factory.CreateConnectionAsync();

        await using var channel =
            await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        var properties = new BasicProperties
        {
            Persistent = true
        };

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: queueName,
            mandatory: false,
            basicProperties: properties,
            body: body
        );
    }
}