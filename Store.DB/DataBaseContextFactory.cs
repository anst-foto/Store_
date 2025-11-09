using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Store.DB;

public class DataBaseContextFactory : IDesignTimeDbContextFactory<DataBaseContext>
{
    public DataBaseContext CreateDbContext(string[] args)
    {
        var connectionString = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build()
            .GetConnectionString("DefaultConnection");

        if (string.IsNullOrEmpty(connectionString))
            throw new EmptyConnectionStringException();

        var optionsBuilder = new DbContextOptionsBuilder<DataBaseContext>()
            .UseLazyLoadingProxies()
            .UseNpgsql();
        return new DataBaseContext(optionsBuilder.Options);
    }
}
