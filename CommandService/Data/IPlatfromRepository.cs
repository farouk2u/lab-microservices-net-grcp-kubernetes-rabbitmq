namespace CommandService.Data;

using CommandService.Models;

public interface IPlatformRepository
{
    bool SaveChanges();

    IEnumerable<Platform> GetAllPlatforms();

    bool ExternalPlatformExists(int externalId);

    Platform? GetPlatformById(int id);

    void CreatePlatform(Platform plat);
}
