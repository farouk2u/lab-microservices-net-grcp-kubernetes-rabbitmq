namespace CommandService.Data;
using CommandService.Models;
using System.Collections.Generic;
using System.Linq;  
using CommandService.SyncDataServices.Grpc;
using Microsoft.AspNetCore.Builder;
public static class PrepDb
{
    public static void PrepPopulation(IApplicationBuilder applicationBuilder)
    {
        using (var serviceScope = applicationBuilder.ApplicationServices.CreateScope())
        {
            var grpcClient = serviceScope.ServiceProvider.GetService<IPlatformDataClient>();

            var platforms = grpcClient.ReturnAllPlatforms();

            SeedData(serviceScope.ServiceProvider.GetService<IPlatformRepository>(), platforms);
        }
    }
    
    private static void SeedData(IPlatformRepository repository, IEnumerable<Platform> platforms)
    {
        Console.WriteLine(" ... Seeding new platforms...");

        foreach (var plat in platforms)
        {
            if(!repository.ExternalPlatformExists(plat.ExternalId))
            {
                repository.CreatePlatform(plat);
            }
            repository.SaveChanges();
        }
    }
}
