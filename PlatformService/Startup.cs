namespace PlatformService;
using Microsoft.EntityFrameworkCore;
using PlatformService.AsyncDataServices;
using PlatformService.Data;
using PlatformService.SyncDataServices.Grpc;
using PlatformService.SyncDataServices.Http;

public class Startup
{
    public Startup(IConfiguration configuration, IWebHostEnvironment env)
    {
        Configuration = configuration;
        Environment = env;
    }

    public IConfiguration Configuration { get; }
    public IWebHostEnvironment Environment { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
      //  services.AddSwaggerGen();
        
        // Add AutoMapper
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
        
        // Add DbContext (InMemory for now)
        if (Environment.IsProduction())
        {
            Console.WriteLine("--> Using MSSQL Db");
            services.AddDbContext<AppDbContext>(opt =>
                opt.UseSqlServer(Configuration.GetConnectionString("PlatformsConn")));
        }
        else
        {
            Console.WriteLine("--> Using InMem Db");
            services.AddDbContext<AppDbContext>(opt =>
                opt.UseInMemoryDatabase("InMem"));
        }
        
        // Add repositories/services here
        services.AddHttpClient<ICommandDataClient, HttpCommandClient>();
        services.AddScoped<IPlatformRepository, PlatformRepository>();
        services.AddSingleton<IMessageBusClient, MessageBusClient>();
        services.AddGrpc();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
          //  app.UseSwagger();
           // app.UseSwaggerUI();
        }

        //app.UseHttpsRedirection();
        app.UseRouting();
        app.UseAuthorization();
        
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapGrpcService<GrpcPlatformService>();
            endpoints.MapGet("/protos/platforms.proto", async context =>
            {
                await context.Response.WriteAsync(System.IO.File.ReadAllText("Protos/platforms.proto"));    
            });

        });

        PrepDb.PrepPopulation(app, env.IsProduction());
    }
}