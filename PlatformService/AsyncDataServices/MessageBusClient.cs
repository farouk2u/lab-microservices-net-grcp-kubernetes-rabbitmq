using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace PlatformService.AsyncDataServices;

public class MessageBusClient : IMessageBusClient
{
    private readonly IConfiguration _configuration;
    private readonly IConnection _connection;
    private readonly IChannel _channel;

    public MessageBusClient(IConfiguration configuration)
    {
        _configuration = configuration;

        var rabbitMqHost = _configuration["RabbitMQ:Host"];
        var rabbitMqPort = _configuration["RabbitMQ:Port"];

        if (string.IsNullOrEmpty(rabbitMqHost) || string.IsNullOrEmpty(rabbitMqPort))
        {
            throw new InvalidOperationException("RabbitMQ configuration is missing.");
        }

        var factory = new ConnectionFactory() { HostName = rabbitMqHost, Port = int.Parse(rabbitMqPort) };

        try
        {
            _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
            _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();

            _channel.ExchangeDeclareAsync(exchange: "platforms-pub-sub", type: ExchangeType.Fanout).GetAwaiter().GetResult();

       

            _connection.ConnectionUnblockedAsync += (sender, args) =>
            {
                Console.WriteLine("--> Connection Unblocked");
                return Task.CompletedTask;
            };
            
            Console.WriteLine("--> Connected to RabbitMQ");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"--> Could not send message to RabbitMQ: {ex.Message}");
            throw;
        }
    }

    public void PublishNewPlatformAsync<T>(T publishedDto)
    {


        if (!_connection.IsOpen)
        {
            Console.WriteLine("--> RabbitMQ connection is closed, not sending");
            return;
        }

        var message = System.Text.Json.JsonSerializer.Serialize(publishedDto);
        var body = System.Text.Encoding.UTF8.GetBytes(message);

          _channel.BasicPublishAsync(
                exchange: "platforms-pub-sub",
                routingKey: "",
                mandatory: false,
                body: body).GetAwaiter().GetResult();

         Console.WriteLine($"--> Published message to RabbitMQ: {message}");       
                
    }
}