namespace CommandService.EventProcessing;
using AutoMapper;
using System.Text.Json;
using CommandService.Dtos;
using CommandService.Models;
using CommandService.Data;

public class EventProcessor : IEventProcessor
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IMapper _mapper;
    private readonly ILogger<EventProcessor> _logger;

    public EventProcessor(IServiceScopeFactory scopeFactory, IMapper mapper, ILogger<EventProcessor> logger)
    {
        _scopeFactory = scopeFactory;
        _mapper = mapper;
        _logger = logger;
    }

    public void ProcessEvent(string message)
    {
        var eventType = DetermineEventType(message);

        switch (eventType)
        {
            case EventType.PlatformPublished:
                AddPlatform(message);
                break;
            default:
                _logger.LogWarning("Could not determine the event type");
                break;
        }
    } 

    private EventType DetermineEventType(string notificationMessage)
    {
        _logger.LogInformation("Determining Event Type");

        var genericEventDto = JsonSerializer.Deserialize<GenericEventDto>(notificationMessage);

        return genericEventDto?.Event switch
        {
            "Platform_Published" => EventType.PlatformPublished,
            _ => EventType.Undetermined
        };
    }

    private void AddPlatform(string platformPublishedMessage)
    {
        using (var scope = _scopeFactory.CreateScope())
        {
            var repo = scope.ServiceProvider.GetRequiredService<IPlatformRepository>();

            var platformPublishedDto = JsonSerializer.Deserialize<PlatformPublishedDto>(platformPublishedMessage);

            try
            {
                var platform = _mapper.Map<Platform>(platformPublishedDto);
                if (!repo.ExternalPlatformExists(platform.ExternalId))
                {
                    repo.CreatePlatform(platform);
                    repo.SaveChanges();
                    _logger.LogInformation("Platform added in CommandService Async!");
                }
                else
                {
                    _logger.LogInformation($"Platform already exists: {platform.ExternalId}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Could not add Platform to DB: {ex.Message}");
            }
        }
    }

    enum EventType
    {
        PlatformPublished,
        Undetermined
    }


}