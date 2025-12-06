namespace PlatformService.Dtos;

public record PlatformPublishedDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Event { get; set; } = string.Empty;
}