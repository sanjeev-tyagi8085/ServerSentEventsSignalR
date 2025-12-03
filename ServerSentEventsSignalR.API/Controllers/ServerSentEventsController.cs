using Microsoft.AspNetCore.Mvc;

namespace ServerSentEventsSignalR.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServerSentEventsController : ControllerBase
{
    private readonly ILogger<ServerSentEventsController> _logger;

    public ServerSentEventsController(ILogger<ServerSentEventsController> logger)
    {
        _logger = logger;
    }

    [HttpGet("stream")]
    public async Task StreamEvents(CancellationToken cancellationToken)
    {
        Response.Headers["Content-Type"] = "text/event-stream";
        Response.Headers["Cache-Control"] = "no-cache";
        Response.Headers["Connection"] = "keep-alive";

        var counter = 0;
        while (!cancellationToken.IsCancellationRequested)
        {
            var data = $"data: {DateTime.Now:yyyy-MM-dd HH:mm:ss} - Event #{counter}\n\n";
            await Response.WriteAsync(data, cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
            
            counter++;
            await Task.Delay(2000, cancellationToken); // Send event every 2 seconds
        }
    }

    [HttpGet("stream/custom")]
    public async Task StreamCustomEvents([FromQuery] int interval = 1000, CancellationToken cancellationToken = default)
    {
        Response.Headers["Content-Type"] = "text/event-stream";
        Response.Headers["Cache-Control"] = "no-cache";
        Response.Headers["Connection"] = "keep-alive";

        var counter = 0;
        while (!cancellationToken.IsCancellationRequested)
        {
            var eventData = new
            {
                Id = counter,
                Timestamp = DateTime.Now,
                Message = $"Custom event number {counter}",
                Data = new { Value = counter * 10, Status = "active" }
            };

            var jsonData = System.Text.Json.JsonSerializer.Serialize(eventData);
            var sseData = $"id: {counter}\nevent: custom-event\ndata: {jsonData}\n\n";
            
            await Response.WriteAsync(sseData, cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
            
            counter++;
            await Task.Delay(interval, cancellationToken);
        }
    }

    [HttpPost("trigger")]
    public IActionResult TriggerEvent([FromBody] EventRequest request)
    {
        // In a real scenario, this would trigger an event that SSE clients are listening to
        _logger.LogInformation("Event triggered: {Message}", request.Message);
        return Ok(new { success = true, message = "Event triggered", timestamp = DateTime.Now });
    }
}

public class EventRequest
{
    public string Message { get; set; } = string.Empty;
}

