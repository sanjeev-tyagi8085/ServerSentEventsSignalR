using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ServerSentEventsSignalR.Application.Interfaces;
using ServerSentEventsSignalR.Domain;

namespace ServerSentEventsSignalR.Infrastructure.Services;

public sealed class ProductMonitorService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IProductNotifier _notifier;
    private readonly ILogger<ProductMonitorService> _logger;
    private readonly TimeSpan _pollInterval = TimeSpan.FromSeconds(2);

    private readonly Dictionary<int, ProductSnapshot> _snapshot = new();

    public ProductMonitorService(
        IServiceScopeFactory scopeFactory,
        IProductNotifier notifier,
        ILogger<ProductMonitorService> logger)
    {
        _scopeFactory = scopeFactory;
        _notifier = notifier;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Product monitor started (interval: {Interval} seconds)", _pollInterval.TotalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckForChangesAsync(stoppingToken);
                await Task.Delay(_pollInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // graceful shutdown
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Product monitor iteration failed.");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        _logger.LogInformation("Product monitor stopped.");
    }

    private async Task CheckForChangesAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IProductRepository>();

        var products = await repository.GetAllOrderedByIdAsync(cancellationToken);

        var seenIds = new HashSet<int>();

        foreach (var product in products)
        {
            seenIds.Add(product.Id);

            var current = new ProductSnapshot(product);

            if (!_snapshot.TryGetValue(product.Id, out var previous))
            {
                _snapshot[product.Id] = current;
                await _notifier.NotifyChangeAsync("Insert", product, cancellationToken);
                continue;
            }

            if (!current.Equals(previous))
            {
                _snapshot[product.Id] = current;
                await _notifier.NotifyChangeAsync("Update", product, cancellationToken);
            }
        }

        var deletedIds = _snapshot.Keys.Except(seenIds).ToList();
        foreach (var deletedId in deletedIds)
        {
            _snapshot.Remove(deletedId);
            
            // Broadcast deletion
            await _notifier.NotifyChangeAsync("Delete", new Product { Id = deletedId }, cancellationToken);
        }
    }

    private sealed record ProductSnapshot(int Id, string Name, decimal Price, DateTime CreatedAt)
    {
        public ProductSnapshot(Product product) : this(product.Id, product.Name, product.Price, product.CreatedAt)
        {
        }
    }
}


