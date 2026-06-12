using MediatR;
using Microsoft.EntityFrameworkCore;
using SmartWarehouse.API.Infrastructure;

namespace SmartWarehouse.API.Application.Products.Queries;

public record ProductDto(Guid Id, string Name, string Sku, int Quantity, decimal Price);

public record GetProductsQuery() : IRequest<List<ProductDto>>;

public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, List<ProductDto>>
{
    private readonly AppDbContext _context;

    public GetProductsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products
            .Select(p => new ProductDto(p.Id, p.Name, p.Sku, p.Quantity, p.Price))
            .ToListAsync(cancellationToken);
    }
}