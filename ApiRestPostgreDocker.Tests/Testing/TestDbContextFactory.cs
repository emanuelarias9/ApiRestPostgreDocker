using ApiRestPostgreDocker.Context;
using Microsoft.EntityFrameworkCore;

namespace ApiRestPostgreDocker.Tests.Testing;

public static class TestDbContextFactory
{
    public static AppDbContext CreateInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var context = new AppDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }
}
