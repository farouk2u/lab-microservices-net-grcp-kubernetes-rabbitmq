namespace CommandService.Profiles;
using AutoMapper;
using CommandService.Dtos;
using CommandService.Models;
public class PlatformsProfile : Profile
{
    public PlatformsProfile()
    {
        // Source -> Target
        CreateMap<Platform, PlatformReadDto>();
        CreateMap<PlatformCreateDto, Platform>();
    }
}