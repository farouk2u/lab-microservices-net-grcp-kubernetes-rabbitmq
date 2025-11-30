namespace CommandService.Data
{
    using Microsoft.EntityFrameworkCore;
    using CommandService.Models;
    
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Command> Commands { get; set; }
        public DbSet<Platform> Platforms { get; set; }
    }
}