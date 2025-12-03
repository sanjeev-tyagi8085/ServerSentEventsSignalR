using Microsoft.EntityFrameworkCore;
using ServerSentEventsSignalR.Application.Interfaces;
using ServerSentEventsSignalR.Domain;
using ServerSentEventsSignalR.Infrastructure.Data;

namespace ServerSentEventsSignalR.Infrastructure.Data;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllOrderedByIdAsync(CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .OrderBy(p => p.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Product>> GetRecentAsync(CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .Take(50)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
