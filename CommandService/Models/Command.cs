namespace CommandService.Models;
using System.ComponentModel.DataAnnotations;

public class Command
{
    [Key]
    [Required]
    public int Id { get; set; }
    
    [Required]
    public string HowTo { get; set; } = string.Empty;
    [Required]
    public string Line { get; set; } = string.Empty;

    [Required]
    public int PlatformId { get; set; }
}