using AzureBusSender.Services;

namespace AzureBusSender.Factory;

public interface IServiceBusClientFactory
{
    IServiceBusReaderService? GetReaderService(string? connectionName);
    IServiceBusSenderService? GetSenderService(string? connectionName);
}
