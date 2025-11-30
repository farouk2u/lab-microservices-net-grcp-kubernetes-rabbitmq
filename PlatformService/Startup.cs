namespace PlatformService;
using Microsoft.EntityFrameworkCore;
using PlatformService.Data;
using PlatformService.SyncDataServices.Http;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
      //  services.AddSwaggerGen();
        
        // Add AutoMapper
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
        
        // Add DbContext (InMemory for now)
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseInMemoryDatabase("InMem"));
        
        // Add repositories/services here
        services.AddHttpClient<ICommandDataClient, HttpCommandClient>();
        services.AddScoped<IPlatformRepository, PlatformRepository>();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
          //  app.UseSwagger();
           // app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseAuthorization();
        
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });

        PrepDb.PrepPopulation(app, env.IsProduction());
    }
}