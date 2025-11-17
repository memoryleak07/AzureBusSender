using Azure.Messaging.ServiceBus;
using AzureBusSender.Models;

namespace AzureBusSender.Services;

public class ServiceBusReaderService : IServiceBusReaderService
{
    private readonly ServiceBusClient _client;
    private readonly string _queueOrTopicName;
    private readonly string _subscriptionName;
    private readonly ILogger<ServiceBusReaderService> _logger;

    public ServiceBusReaderService(
        ServiceBusClient client,
        string queueOrTopicName,
        string subscriptionName,
        ILogger<ServiceBusReaderService> logger)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _queueOrTopicName = queueOrTopicName ?? throw new ArgumentNullException(nameof(queueOrTopicName));
        _subscriptionName = subscriptionName ?? throw new ArgumentNullException(nameof(subscriptionName));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<ICollection<ServiceBusMessageRecord>> PeekMessagesAsync(
        int maxMessages = 100,
        long? fromSequenceNumber = null,
        CancellationToken cancellationToken = default)
    {
        var messageRecords = new List<ServiceBusMessageRecord>();

        try
        {
            await using var receiver = string.IsNullOrEmpty(_subscriptionName) 
                ? _client.CreateReceiver(_queueOrTopicName) 
                : _client.CreateReceiver(_queueOrTopicName, _subscriptionName);

            var peekedMessages = await receiver.PeekMessagesAsync(maxMessages, fromSequenceNumber, cancellationToken);

            foreach (var message in peekedMessages)
            {
                messageRecords.Add(new ServiceBusMessageRecord
                {
                    MessageId = message.MessageId,
                    Timestamp = message.EnqueuedTime.DateTime,
                    Status = "Active",
                    MessageType = message.ContentType ?? "Unknown",
                    Body = message.Body.ToString(),
                    SequenceNumber = message.SequenceNumber,
                    DeliveryCount = message.DeliveryCount,
                    CorrelationId = message.CorrelationId,
                    SessionId = message.SessionId,
                    TimeToLive = message.TimeToLive,
                    Properties = message.ApplicationProperties.ToDictionary(k => k.Key, v => v.Value?.ToString() ?? string.Empty)
                });
            }

            _logger.LogInformation("Peeked {Count} messages from queue {QueueName}", messageRecords.Count, _queueOrTopicName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error peeking messages from queue {QueueName}", _queueOrTopicName);
            throw;
        }

        return messageRecords;
    }

    public async Task<ICollection<ServiceBusMessageRecord>> PeekDeadLetterMessagesAsync(
        int maxMessages = 100,
        long? fromSequenceNumber = null,
        CancellationToken cancellationToken = default)
    {
        var messageRecords = new List<ServiceBusMessageRecord>();

        try
        {
            var deadLetterQueueName = $"{_queueOrTopicName}/$deadletterqueue";
            var receiverOptions = new ServiceBusReceiverOptions
            {
                SubQueue = SubQueue.DeadLetter
            };
            await using var receiver = string.IsNullOrEmpty(_subscriptionName)
                ? _client.CreateReceiver(_queueOrTopicName, receiverOptions)
                : _client.CreateReceiver(_queueOrTopicName, _subscriptionName, receiverOptions);

            var peekedMessages = await receiver.PeekMessagesAsync(maxMessages, fromSequenceNumber, cancellationToken);

            foreach (var message in peekedMessages)
            {
                // Extract dead letter reason from properties
                message.ApplicationProperties.TryGetValue("DeadLetterReason", out var deadLetterReason);
                message.ApplicationProperties.TryGetValue("DeadLetterErrorDescription", out var deadLetterDescription);

                messageRecords.Add(new ServiceBusMessageRecord
                {
                    MessageId = message.MessageId,
                    Timestamp = message.EnqueuedTime.DateTime,
                    Status = "Dead Letter",
                    MessageType = message.ContentType ?? "Unknown",
                    Body = message.Body.ToString(),
                    SequenceNumber = message.SequenceNumber,
                    DeliveryCount = message.DeliveryCount,
                    CorrelationId = message.CorrelationId,
                    SessionId = message.SessionId,
                    TimeToLive = message.TimeToLive,
                    DeadLetterReason = deadLetterReason?.ToString() ?? "Unknown",
                    DeadLetterDescription = deadLetterDescription?.ToString() ?? string.Empty,
                    Properties = message.ApplicationProperties.ToDictionary(k => k.Key, v => v.Value?.ToString() ?? string.Empty)
                });
            }

            _logger.LogInformation("Peeked {Count} dead letter messages from queue {QueueName}", messageRecords.Count, _queueOrTopicName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error peeking dead letter messages from queue {QueueName}", _queueOrTopicName);
            throw;
        }

        return messageRecords;
    }
}
