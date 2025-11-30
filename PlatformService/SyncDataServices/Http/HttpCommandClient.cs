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
    private readonly IConfiguration _configuration;


    public HttpCommandClient(HttpClient httpClient, ILogger<HttpCommandClient> logger, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task SendPlatformToCommand(PlatformReadDto platform)
    {
        _logger.LogInformation("--> Sending Platform to CommandService...");
        
        var response = await _httpClient.PostAsJsonAsync($"{_configuration["CommandServiceUrl"]}", platform);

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