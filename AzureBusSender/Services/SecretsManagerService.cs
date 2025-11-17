using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using AzureBusSender.Models;

namespace AzureBusSender.Services;

public class SecretsManagerService : ISecretsManagerService 
{
    private readonly string _secretFileName = "secrets.dat";
    private readonly string _filePath;
    private readonly byte[] _entropy = Encoding.UTF8.GetBytes("we-are-safe");
    private readonly ILogger<SecretsManagerService> _logger;

    public SecretsManagerService(ILogger<SecretsManagerService> logger)
    {
        _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _secretFileName);
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void SaveSecrets(IList<ServiceBusSetting> settings)
    {
        var secretData = settings.Select(s => new
        {
            s.Selected,
            s.ConnectionName,
            s.QueueOrTopicName,
            s.SubscriptionName,
            Policies = s.Policies.Select(policy => new
            {
                policy.PolicyId,
                policy.Claim,
                ConnectionString = Convert.ToBase64String(ProtectedData.Protect(
                    Encoding.UTF8.GetBytes(policy.ConnectionString),
                    _entropy,
                    DataProtectionScope.CurrentUser
                ))
            }).ToList(),
        }).ToList();

        File.WriteAllText(_filePath, JsonSerializer.Serialize(secretData));
    }

    public IList<ServiceBusSetting> LoadSecrets()
    {
        if (!File.Exists(_filePath))
        {
            _logger.LogWarning("Secret file not found.");
            return [];
        }

        try
        {
            var secretData = JsonSerializer.Deserialize<ServiceBusSetting[]>(File.ReadAllText(_filePath))
                ?? throw new InvalidOperationException("Failed to deserialize secret data.");

            return [.. secretData.Select(s => new ServiceBusSetting
            {
                Selected = s.Selected,
                ConnectionName = s.ConnectionName,
                QueueOrTopicName = s.QueueOrTopicName,
                SubscriptionName = s.SubscriptionName,
                Policies = [.. s.Policies.Select(policy => new ServiceBusSetting.Policy
                {
                    PolicyId = policy.PolicyId,
                    Claim = policy.Claim,
                    ConnectionString = DecryptBase64(policy.ConnectionString)
                })]
            })];
        }
        catch (Exception ex)
        {
            File.Delete(_filePath);
            _logger.LogError(ex, "Failed to load or decrypt secrets.");
            return [];
        }
    }

    private string DecryptBase64(string base64)
    {
        var bytes = Convert.FromBase64String(base64);
        var decrypted = ProtectedData.Unprotect(
            bytes,
            _entropy,
            DataProtectionScope.CurrentUser
        );
        return Encoding.UTF8.GetString(decrypted);
    }
}
