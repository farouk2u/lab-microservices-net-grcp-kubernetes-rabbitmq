namespace CommandService;
using Microsoft.EntityFrameworkCore;
using CommandService.Data;
using CommandService.AsyncDataServices;
using CommandService.EventProcessing;
using CommandService.SyncDataServices.Grpc;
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
        services.AddHostedService<MessageBusSubscriber>();
      //  services.AddSwaggerGen();
        
        // Add AutoMapper
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
        
        // Add DbContext (InMemory for now)
        services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("InMem"));
        // Add repositories/services here
        services.AddScoped<ICommandRepository, CommandRepository>();
        services.AddScoped<IPlatformRepository, PlatformRepository>();
        services.AddSingleton<IEventProcessor, EventProcessor>();
        services.AddScoped<IPlatformDataClient, PlatformDataClient>();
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

       PrepDb.PrepPopulation(app);
    }
}