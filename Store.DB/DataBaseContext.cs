using Microsoft.EntityFrameworkCore;

namespace Store.DB;

public class DataBaseContext(DbContextOptions<DataBaseContext> options)
    : DbContext(options)
{
    public DbSet<Account> Accounts { get; set; }
}
