using AzureBusSender.Models;

namespace AzureBusSender.Services;

public interface ISecretsManagerService
{
    void SaveSecrets(IList<ServiceBusSetting> settings);
    IList<ServiceBusSetting> LoadSecrets();
}
