namespace CommandService.AsyncDataServices;

using CommandService.EventProcessing;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

public class MessageBusSubscriber : BackgroundService
{
    private readonly IEventProcessor _eventProcessor;
    private readonly IConfiguration _configuration;
    private IConnection _connection;
    private IChannel _channel;
    private readonly string _queueName = "platforms-queue";


    public MessageBusSubscriber(IEventProcessor eventProcessor, IConfiguration configuration)
    {
        _eventProcessor = eventProcessor;
        _configuration = configuration;
    }

    private void IntializeRabbitMQ()
    {
        var factory = new ConnectionFactory()
        {
            HostName = _configuration["RabbitMQ:Host"],
            Port = int.Parse(_configuration["RabbitMQ:Port"])
        };

        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
        _channel.ExchangeDeclareAsync(exchange: "platforms-pub-sub", type: ExchangeType.Fanout).GetAwaiter().GetResult();
        _channel.QueueDeclareAsync(queue: _queueName,
                                   durable: false,
                                   exclusive: false,
                                   autoDelete: false,
                                   arguments: null).GetAwaiter().GetResult();
        _channel.QueueBindAsync(queue: _queueName,
                                      exchange: "platforms-pub-sub",
                                      routingKey: "").GetAwaiter().GetResult();

        Console.WriteLine("--> Listening on the Message Bus...");
        _connection.ConnectionShutdownAsync += (sender, args) =>
        {
            Console.WriteLine("--> Connection Shutdown");
            return Task.CompletedTask;
        };



    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        stoppingToken.ThrowIfCancellationRequested();
        IntializeRabbitMQ();
        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.ReceivedAsync += async (sender, ea) =>
        {
            Console.WriteLine("--> Event Received!");
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);
            _eventProcessor.ProcessEvent(message);
        };
        _channel.BasicConsumeAsync(queue: _queueName,
                                     autoAck: true,
                                     consumer: consumer).GetAwaiter().GetResult();



        return Task.CompletedTask;
    }


}