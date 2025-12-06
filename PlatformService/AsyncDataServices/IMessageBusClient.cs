namespace PlatformService.AsyncDataServices;

public interface IMessageBusClient
{
    void PublishNewPlatformAsync<T>(T publishedDto);
}