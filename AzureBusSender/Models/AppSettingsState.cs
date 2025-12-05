using AzureBusSender.Services;

namespace AzureBusSender.Models;

public class AppSettingsState
{
    private readonly ISecretsManagerService _secretsManagerService;
    private bool _isConfigured;

    public AppSettingsState(ISecretsManagerService secretsManagerService)
    {
        _secretsManagerService = secretsManagerService;
        TryLoadSecretsOnStartup();
    }

    public bool IsConfigured
    {
        get => _isConfigured;
        private set
        {
            if (_isConfigured != value)
            {
                _isConfigured = value;
                NotifyStateChanged();
            }
        }
    }

    public ServiceBusSetting? CurrentConnection => Settings.FirstOrDefault(s => s.Selected);
    public IList<ServiceBusSetting> Settings { get; private set; } = [];
    public event Action? OnChange;

    private void TryLoadSecretsOnStartup()
    {
        IsConfigured = false;
        var serviceBusSettings = _secretsManagerService.LoadSecrets();
        if (serviceBusSettings is not null && serviceBusSettings.Any())
        {
            IsConfigured = true;
            Settings = serviceBusSettings;
        }
    }

    public void UpdateSettings(IList<ServiceBusSetting> newSettings)
    {
        Settings = newSettings ?? throw new ArgumentNullException(nameof(newSettings));
        IsConfigured = true;
        NotifyStateChanged();
    }

    public void ClearConfigurations()
    {
        IsConfigured = false;
        NotifyStateChanged();
    }

    public ServiceBusSetting? GetSelectedConnection() => Settings
        .FirstOrDefault(s => s.Selected);

    public ServiceBusSetting? GetSelectedConnection(ServiceBusSetting.Claim claim) => Settings
        .FirstOrDefault(s => s.Selected && s.Policies.FirstOrDefault(p => p.Claim == claim) is not null);

    private void NotifyStateChanged()
    {
        var syncContext = SynchronizationContext.Current;
        if (syncContext != null)
        {
            syncContext.Post(_ => OnChange?.Invoke(), null);
        }
        else
        {
            OnChange?.Invoke();
        }
    }
}