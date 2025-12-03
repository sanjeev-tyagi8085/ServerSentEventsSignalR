using ServerSentEventsSignalR.Domain;

namespace ServerSentEventsSignalR.Application.Interfaces;

public interface IProductNotifier
{
    Task NotifyChangeAsync(string changeType, Product product, CancellationToken cancellationToken);
}
