using System.Threading.Tasks;
using ApiRestPostgreDocker.Context;
using ApiRestPostgreDocker.Model;

namespace ApiRestPostgreDocker.Tests.Testing;

public static class TestDataSeeder
{
    public static async Task SeedMarcasAsync(AppDbContext context)
    {
        context.MarcasAutos.AddRange(
            new MarcasAutos { Id = 1, Nombre = "Toyota" },
            new MarcasAutos { Id = 2, Nombre = "Ford" },
            new MarcasAutos { Id = 3, Nombre = "Chevrolet" }
        );
        await context.SaveChangesAsync();
    }
}
