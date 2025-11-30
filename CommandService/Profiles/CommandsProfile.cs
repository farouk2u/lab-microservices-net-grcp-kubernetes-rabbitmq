namespace CommandService.Profiles;
using AutoMapper;
using CommandService.Dtos;
using CommandService.Models;
public class CommandsProfile : Profile
{
    public CommandsProfile()
    {
        // Source -> Target
        CreateMap<Command, CommandReadDto>();
        CreateMap<CommandCreateDto, Command>();
    }
}