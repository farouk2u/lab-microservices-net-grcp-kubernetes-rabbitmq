namespace CommandService.Data;

using CommandService.Models;

public interface IPlatformRepository
{
    bool SaveChanges();

    IEnumerable<Platform> GetAllPlatforms();

    Platform? GetPlatformById(int id);

    void CreatePlatform(Platform plat);
}
