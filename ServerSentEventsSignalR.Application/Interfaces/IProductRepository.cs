using ServerSentEventsSignalR.Domain;

namespace ServerSentEventsSignalR.Application.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllOrderedByIdAsync(CancellationToken cancellationToken);
    Task<List<Product>> GetRecentAsync(CancellationToken cancellationToken);
    Task AddAsync(Product product, CancellationToken cancellationToken);
}
