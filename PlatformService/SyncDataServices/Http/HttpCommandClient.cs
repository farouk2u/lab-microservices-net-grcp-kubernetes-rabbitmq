namespace PlatformService.SyncDataServices.Http;

using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using PlatformService.Dtos;

public class HttpCommandClient : ICommandDataClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<HttpCommandClient> _logger;

    public HttpCommandClient(HttpClient httpClient, ILogger<HttpCommandClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task SendPlatformToCommand(PlatformReadDto platform)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/commands/platforms", platform);

        if (response.IsSuccessStatusCode)
        {
            _logger.LogInformation("--> Sync POST to CommandService was OK!");
        }
        else
        {
            _logger.LogError("--> Sync POST to CommandService failed.");
        }
    }
}