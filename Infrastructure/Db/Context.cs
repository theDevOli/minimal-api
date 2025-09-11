using MinimalApi.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace MinimalApi.Infrastructure.Db;

public class Context : DbContext
{
    public Context() { }

    public Context(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("mysql")!;
    }

    private readonly string? _connectionString;
    public DbSet<Administrator> Administrators { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // If _connectionString is null (design-time), get it from environment or hardcode for migrations
            var connectionString = _connectionString ??
                Environment.GetEnvironmentVariable("ConnectionStrings__mysql") ??
                "Server=localhost;Port=3306;Database=mydb;User=myuser;Password=mypass;";

            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrator>().HasData(
            new Administrator
            {
                Id = Guid.NewGuid(),
                Email = "administrator@email.com",
                Password = "123456",
                Role = "adm"
            }
        );
    }
}