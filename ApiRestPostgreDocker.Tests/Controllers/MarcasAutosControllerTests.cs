using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ApiRestPostgreDocker.Controllers;
using ApiRestPostgreDocker.Context;
using ApiRestPostgreDocker.Model;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using ApiRestPostgreDocker.Tests.Testing;

namespace ApiRestPostgreDocker.Tests.Controllers;

public class MarcasAutosControllerTests
{
    [Fact]
    public async Task GetMarcasAutos_ReturnsListWithExpectedItems()
    {
        // Arrange
        var dbName = nameof(GetMarcasAutos_ReturnsListWithExpectedItems);
        using var context = TestDbContextFactory.CreateInMemoryContext(dbName);
        await TestDataSeeder.SeedMarcasAsync(context);
        var controller = new MarcasAutosController(context);

        // Act
        var actionResult = await controller.GetMarcasAutos();

        // Assert
        var result = Assert.IsType<ActionResult<IEnumerable<MarcasAutos>>>(actionResult);
        Assert.Null(result.Result); 
        var marcas = Assert.IsAssignableFrom<IEnumerable<MarcasAutos>>(result.Value);

        Assert.Contains(marcas, m => m.Nombre == "Toyota");
        Assert.Contains(marcas, m => m.Nombre == "Ford");
        Assert.Contains(marcas, m => m.Nombre == "Chevrolet");
    }
}
