using AzureBusSender.Models;

namespace AzureBusSender.Services;

public interface IServiceBusSenderService
{
    Task SendMessageAsync(ServiceBusMessageData message, CancellationToken cancellationToken);
    Task SendMessagesAsync<T>(IEnumerable<T> messages, CancellationToken cancellationToken);
}
