using Microsoft.EntityFrameworkCore;
using SmartWarehouse.API.Application.Products.Commands;
using SmartWarehouse.API.Infrastructure;
using Xunit;

namespace SmartWarehouse.UnitTests.Application.Products.Commands;

public class CreateProductCommandHandlerTests
{
    private AppDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldAddProductToDatabase()
    {
        using var context = CreateInMemoryDbContext();
        var handler = new CreateProductCommandHandler(context);
        var command = new CreateProductCommand("Test Scanner", "TEST-2026", 10, 150.00m);

        var result = await handler.Handle(command, CancellationToken.None);

        Assert.NotEqual(Guid.Empty, result);

        var productInDb = await context.Products.FirstOrDefaultAsync(p => p.Id == result);
        Assert.NotNull(productInDb);
        Assert.Equal("Test Scanner", productInDb.Name);
        Assert.Equal("TEST-2026", productInDb.Sku);
        Assert.Equal(10, productInDb.Quantity);
        Assert.Equal(150.00m, productInDb.Price);
    }
}