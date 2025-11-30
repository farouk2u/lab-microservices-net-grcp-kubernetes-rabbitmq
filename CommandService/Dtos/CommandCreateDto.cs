namespace CommandService.Dtos;
public class CommandCreateDto
{
    public string HowTo { get; set; } = string.Empty;
    public string Line { get; set; } = string.Empty;
    public int PlatformId { get; set; }
} 