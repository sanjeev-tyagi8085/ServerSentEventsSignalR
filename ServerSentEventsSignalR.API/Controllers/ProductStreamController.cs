using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using ServerSentEventsSignalR.Application.Interfaces;
using ServerSentEventsSignalR.Application.Services;

namespace ServerSentEventsSignalR.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductStreamController : ControllerBase
{
    private readonly IProductRepository _repository;
    private readonly ProductBroadcaster _broadcaster;
    private readonly ILogger<ProductStreamController> _logger;

    public ProductStreamController(
        IProductRepository repository,
        ProductBroadcaster broadcaster,
        ILogger<ProductStreamController> logger)
    {
        _repository = repository;
        _broadcaster = broadcaster;
        _logger = logger;
    }

    [HttpGet("sse")]
    public async Task StreamProducts(CancellationToken cancellationToken)
    {
        Response.Headers["Content-Type"] = "text/event-stream";
        Response.Headers["Cache-Control"] = "no-cache";
        Response.Headers["Connection"] = "keep-alive";

        _logger.LogInformation("SSE client connected for product snapshots");

        // 1. Send initial snapshot
        // 1. Send initial snapshot
        var snapshot = await _repository.GetRecentAsync(cancellationToken);

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        var initialPayload = JsonSerializer.Serialize(new
        {
            timestamp = DateTime.UtcNow,
            products = snapshot
        }, jsonOptions);

        await SendSseEventAsync("productSnapshot", initialPayload, cancellationToken);

        // 2. Stream real-time updates
        try
        {
            await foreach (var change in _broadcaster.SubscribeAsync(cancellationToken))
            {
                var updatePayload = JsonSerializer.Serialize(new
                {
                    timestamp = DateTime.UtcNow,
                    changeType = change.ChangeType,
                    product = change.Product
                }, jsonOptions);

                await SendSseEventAsync("productUpdate", updatePayload, cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            // Client disconnected
        }
        
        _logger.LogInformation("SSE client disconnected for product snapshots");
    }

    private async Task SendSseEventAsync(string eventName, string data, CancellationToken cancellationToken)
    {
        var sseFrame = $"event: {eventName}\ndata: {data}\n\n";
        await Response.WriteAsync(sseFrame, cancellationToken);
        await Response.Body.FlushAsync(cancellationToken);
    }
}

