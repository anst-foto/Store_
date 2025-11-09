using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Store.DB;

public class DataBaseContextFactory : IDesignTimeDbContextFactory<DataBaseContext>
{
    public static string GetConnectionString()
    {
        var connectionString = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build()
            .GetConnectionString("DefaultConnection");

        return connectionString ?? throw new EmptyConnectionStringException();
    }
    public DataBaseContext CreateDbContext(string[] args)
    {
        var connectionString = GetConnectionString();

        var optionsBuilder = new DbContextOptionsBuilder<DataBaseContext>()
            .UseNpgsql(connectionString);
        return new DataBaseContext(optionsBuilder.Options);
    }
}
