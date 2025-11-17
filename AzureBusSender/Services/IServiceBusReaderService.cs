using AzureBusSender.Models;

namespace AzureBusSender.Services;

public interface IServiceBusReaderService
{
    Task<ICollection<ServiceBusMessageRecord>> PeekMessagesAsync(
        int maxMessages = 100, 
        long? fromSequenceNumber = null, 
        CancellationToken cancellationToken = default);
    Task<ICollection<ServiceBusMessageRecord>> PeekDeadLetterMessagesAsync(
        int maxMessages = 100, 
        long? fromSequenceNumber = null, 
        CancellationToken cancellationToken = default);
}
