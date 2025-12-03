using Microsoft.AspNetCore.SignalR;
using ServerSentEventsSignalR.Application.Interfaces;
using ServerSentEventsSignalR.Application.Services;
using ServerSentEventsSignalR.Domain;
using ServerSentEventsSignalR.Hubs;

namespace ServerSentEventsSignalR.API.Services;

public class SignalRProductNotifier : IProductNotifier
{
    private readonly IHubContext<ProductHub> _hubContext;
    private readonly ProductBroadcaster _broadcaster;
    private readonly ILogger<SignalRProductNotifier> _logger;

    public SignalRProductNotifier(
        IHubContext<ProductHub> hubContext,
        ProductBroadcaster broadcaster,
        ILogger<SignalRProductNotifier> logger)
    {
        _hubContext = hubContext;
        _broadcaster = broadcaster;
        _logger = logger;
    }

    public async Task NotifyChangeAsync(string changeType, Product product, CancellationToken cancellationToken)
    {
        _logger.LogDebug("Broadcasting {ChangeType} for product {ProductId}", changeType, product.Id);

        // SignalR
        await _hubContext.Clients.All.SendAsync("ProductChanged", new
        {
            changeType,
            product
        }, cancellationToken);

        // SSE
        await _broadcaster.PublishAsync(changeType, product, cancellationToken);
    }
}
