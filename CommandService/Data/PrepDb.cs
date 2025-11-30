namespace CommandService.Data;
using CommandService.Models;
using System.Collections.Generic;
using System.Linq;  

public static class PrepDb
{
    public static void PrepPopulation(IApplicationBuilder app, bool isProd)
    {
        using (var serviceScope = app.ApplicationServices.CreateScope())
        {
            SeedData(serviceScope.ServiceProvider.GetService<AppDbContext>(), isProd);
        }
    }

    private static void SeedData(AppDbContext? context, bool isProd)
    {


        if (context == null || context.Commands.Any())
        {
            Console.WriteLine("--> We already have data");
            return;
        }

        Console.WriteLine("--> Seeding Data...");

        context.Commands.AddRange(
            new Command() { HowTo = "Create a new platform", Line = "dotnet new platform", PlatformId = 1 },
            new Command() { HowTo = "Run migrations", Line = "dotnet ef database update", PlatformId = 1 },
            new Command() { HowTo = "List platforms", Line = "dotnet list platform", PlatformId = 1 }
        );

        context.SaveChanges();
    }
}