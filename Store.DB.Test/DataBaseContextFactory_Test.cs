namespace Store.DB.Test;

public class DataBaseContextFactory_Test
{
    [Fact]
    public void CreateDbContext_Test()
    {
        const string expected = "Server=127.0.0.1;Port=5432;Database=store_db;User Id=postgres;Password=1234;";
        var actual = DataBaseContextFactory.GetConnectionString();

        Assert.Equal(expected, actual);
    }
}
