using Azure.Messaging.ServiceBus;
using AzureBusSender.Models;
using System.Text;
using System.Text.Json;

namespace AzureBusSender.Services;

public class ServiceBusSenderService : IServiceBusSenderService
{
    private readonly ServiceBusClient _client;
    private readonly string _queueName;
    private readonly ILogger<ServiceBusSenderService> _logger;

    public ServiceBusSenderService(
        ServiceBusClient client,
        string queueName,
        ILogger<ServiceBusSenderService> logger)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _queueName = queueName ?? throw new ArgumentNullException(nameof(queueName));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task SendMessageAsync(ServiceBusMessageData message, CancellationToken cancellationToken)
    {
        try
        {
            var sender = _client.CreateSender(_queueName);
            await sender.SendMessageAsync(CreateServiceBusMessage(message), cancellationToken);
            _logger.LogInformation("Sent message with ID {MessageId} to queue {QueueName}", message.MessageId, _queueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending message with ID {MessageId} to queue {QueueName}", message.MessageId, _queueName);
            throw;
        }
    }

    public async Task SendMessagesAsync<T>(IEnumerable<T> messages, CancellationToken cancellationToken)
    {
        var messageList = messages.ToList();
        if (messageList.Count == 0)
        {
            _logger.LogInformation("No messages to send. Skipping.");
            return;
        }

        try
        {
            var sender = _client.CreateSender(_queueName);
            using var messageBatch = await sender.CreateMessageBatchAsync(cancellationToken).ConfigureAwait(false);
            foreach (var message in messageList)
            {
                var serviceBusMessage = CreateServiceBusMessage(message);

                if (!messageBatch.TryAddMessage(serviceBusMessage))
                {
                    throw new InvalidOperationException("Message is too large to fit in the batch.");
                }
            }

            await sender.SendMessagesAsync(messageBatch, cancellationToken);
            _logger.LogInformation("Sent {MessageCount} messages to queue {QueueName}", messageBatch.Count, _queueName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending messages to queue {QueueName}", _queueName);
            throw;
        }
    }

    private static ServiceBusMessage CreateServiceBusMessage<T>(T messageObject)
    {
        var messageBody = JsonSerializer.Serialize(messageObject);

        return new ServiceBusMessage(Encoding.UTF8.GetBytes(messageBody))
        {
            ContentType = "application/json",
            MessageId = Guid.NewGuid().ToString()
        };
    }

    private static ServiceBusMessage CreateServiceBusMessage(ServiceBusMessageData message)
    {
        var serviceBusMessage = new ServiceBusMessage(message.MessageBody);

        // Set message ID
        if (!string.IsNullOrWhiteSpace(message.MessageId))
        {
            serviceBusMessage.MessageId = message.MessageId;
        }

        // Set correlation ID
        if (!string.IsNullOrWhiteSpace(message.CorrelationId))
        {
            serviceBusMessage.CorrelationId = message.CorrelationId;
        }

        // Set session ID
        if (!string.IsNullOrWhiteSpace(message.SessionId))
        {
            serviceBusMessage.SessionId = message.SessionId;
        }

        // Set Time To Live
        if (message.TimeToLive > 0)
        {
            serviceBusMessage.TimeToLive = TimeSpan.FromSeconds(message.TimeToLive);
        }

        // Set scheduled enqueue time
        if (message.ScheduledEnqueueTime > 0)
        {
            serviceBusMessage.ScheduledEnqueueTime = DateTimeOffset.UtcNow.AddSeconds(message.ScheduledEnqueueTime);
        }

        // Add custom properties
        foreach (var prop in message.CustomProperties.Where(p => !string.IsNullOrWhiteSpace(p.Key)))
        {
            serviceBusMessage.ApplicationProperties[prop.Key] = prop.Value;
        }

        return serviceBusMessage;
    }
}
