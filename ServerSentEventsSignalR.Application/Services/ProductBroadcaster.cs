using System.Threading.Channels;
using ServerSentEventsSignalR.Domain;
using ServerSentEventsSignalR.Application.DTOs;

namespace ServerSentEventsSignalR.Application.Services;

public class ProductBroadcaster
{
    private readonly Channel<ProductChange> _channel;

    public ProductBroadcaster()
    {
        // Unbounded channel for simplicity in this demo.
        // In production, consider BoundedChannel to handle backpressure.
        _channel = Channel.CreateUnbounded<ProductChange>();
    }

    public async Task PublishAsync(string changeType, Product product, CancellationToken cancellationToken = default)
    {
        await _channel.Writer.WriteAsync(new ProductChange(changeType, product), cancellationToken);
    }

    public IAsyncEnumerable<ProductChange> SubscribeAsync(CancellationToken cancellationToken)
    {
        return _channel.Reader.ReadAllAsync(cancellationToken);
    }
}

