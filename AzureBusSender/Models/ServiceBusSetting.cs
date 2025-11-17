namespace AzureBusSender.Models;

public class ServiceBusSetting
{
    public bool Selected { get; set; }
    public string ConnectionName { get; set; } = string.Empty;
    public string QueueOrTopicName { get; set; } = string.Empty;
    public string SubscriptionName { get; set; } = string.Empty;
    public IList<Policy> Policies { get; set; } = [];
    public bool IsConfigured => IsValid();

    public class Policy
    {
        public required string PolicyId { get; set; }
        public required Claim Claim { get; set; }
        public required string ConnectionString { get; set; } = string.Empty;
    }

    public enum Claim
    {
        Manage,
        Send,
        Listen 
    }

    private bool IsValid() => 
        !string.IsNullOrWhiteSpace(ConnectionName) &&
        Policies.Count > 0 &&
        !string.IsNullOrWhiteSpace(QueueOrTopicName) &&
        !string.IsNullOrWhiteSpace(SubscriptionName);
}
