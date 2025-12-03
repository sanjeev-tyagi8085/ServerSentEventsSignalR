using ServerSentEventsSignalR.Domain;

namespace ServerSentEventsSignalR.Application.DTOs;

public record ProductChange(string ChangeType, Product Product);
