using Microsoft.AspNetCore.SignalR;
using ServerSentEventsSignalR.Domain;

namespace ServerSentEventsSignalR.Hubs;

public class ProductHub : Hub
{
    public async Task BroadcastProduct(Product product)
    {
        await Clients.All.SendAsync("ProductAdded", product);
    }
}