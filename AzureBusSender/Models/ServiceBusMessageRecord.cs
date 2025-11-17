namespace AzureBusSender.Models;

public class ServiceBusMessageRecord
{
    public string MessageId { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string Status { get; set; } = string.Empty;
    public string MessageType { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public long SequenceNumber { get; set; }
    public int DeliveryCount { get; set; }
    public string? CorrelationId { get; set; }
    public string? SessionId { get; set; }
    public TimeSpan TimeToLive { get; set; }
    public string DeadLetterReason { get; set; } = string.Empty;
    public string DeadLetterDescription { get; set; } = string.Empty;
    public Dictionary<string, string> Properties { get; set; } = new();
}