using MediatR;
using Microsoft.EntityFrameworkCore;
using SmartWarehouse.API.Infrastructure;

namespace SmartWarehouse.API.Application.Products.Commands;

public record UpdateProductCommand(Guid Id, string Name, string Sku, int Quantity, decimal Price) : IRequest<bool>;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly AppDbContext _context;

    public UpdateProductCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product == null)
        {
            return false;
        }

        product.Name = request.Name;
        product.Sku = request.Sku;
        product.Quantity = request.Quantity;
        product.Price = request.Price;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}