using Azure.Messaging.ServiceBus;
using AzureBusSender.Models;
using AzureBusSender.Services;

namespace AzureBusSender.Factory;

public class ServiceBusClientFactory : IServiceBusClientFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly AppSettingsState _appSettingsState;

    public ServiceBusClientFactory(IServiceProvider serviceProvider, AppSettingsState appSettingsState)
    {
        _serviceProvider = serviceProvider;
        _appSettingsState = appSettingsState;
    }

    public IServiceBusReaderService? GetReaderService(string? connectionName)
    {
        var readerConnection = _appSettingsState.Settings?.FirstOrDefault(s => s.ConnectionName == connectionName);
        if (readerConnection is null)
        {
            return null;
        }

        var listenPolicy = readerConnection.Policies.FirstOrDefault(p => p.Claim is ServiceBusSetting.Claim.Listen);
        if (listenPolicy is null)
        {
            return null;
        }

        var client = new ServiceBusClient(listenPolicy.ConnectionString);
        return new ServiceBusReaderService(
            client,
            readerConnection.QueueOrTopicName,
            readerConnection.SubscriptionName,
            _serviceProvider.GetRequiredService<ILogger<ServiceBusReaderService>>());
    }

    public IServiceBusSenderService? GetSenderService(string? connectionName)
    {
        var readerConnection = _appSettingsState.Settings?.FirstOrDefault(s => s.ConnectionName == connectionName);
        if (readerConnection is null)
        {
            return null;
        }

        var sendPolicy = readerConnection.Policies.FirstOrDefault(p => p.Claim is ServiceBusSetting.Claim.Send);
        if (sendPolicy is null)
        {
            return null;
        }

        var client = new ServiceBusClient(sendPolicy.ConnectionString);
        return new ServiceBusSenderService(
            client,
            readerConnection.QueueOrTopicName,
            _serviceProvider.GetRequiredService<ILogger<ServiceBusSenderService>>());
    }
}