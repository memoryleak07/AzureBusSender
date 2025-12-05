namespace AzureBusSender.Models;

public class ServiceBusMessageData
{
    public ServiceBusMessageData()
    {      
    }

    public ServiceBusMessageData(string messageBody)
    {
        MessageBody = messageBody;
    }

    public string MessageType { get; set; } = Models.MessageType.TextPlain;
    public string MessageBody { get; set; } = string.Empty;
    public List<CustomProperty> CustomProperties { get; set; } = new();
    public string MessageId { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public string SessionId { get; set; } = string.Empty;
    public int TimeToLive { get; set; } = 0;
    public int ScheduledEnqueueTime { get; set; } = 0;
}

public class MessageType
{
    public const string TextPlain = "text/plain";
    public const string TextCsv = "text/csv";
    public const string ApplicationXml = "application/xml";
    public const string ApplicationJson = "application/json";
}

public class CustomProperty
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}
