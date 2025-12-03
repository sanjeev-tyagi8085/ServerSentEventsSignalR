using Microsoft.AspNetCore.SignalR;
using ServerSentEventsSignalR.Domain;

namespace ServerSentEventsSignalR.Hubs;

public class NotificationHub : Hub
{
    public async Task SendNotification(string title, string message)
    {
        await Clients.All.SendAsync("ReceiveNotification", title, message, DateTime.Now);
    }

    public async Task BroadcastToAll(string message)
    {
        await Clients.All.SendAsync("BroadcastMessage", message, DateTime.Now);
    }

    //public async Task SendProductAdded(Product product)
    //{
    //    await Clients.All.SendAsync("NewProductAdded", product);
    //}
}

