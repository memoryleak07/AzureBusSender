using AzureBusSender.Models;
using CsvHelper.Configuration;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace AzureBusSender.Helpers;

public sealed class ServiceBusMessageDataCsvMap : ClassMap<ServiceBusMessageData>
{
    public ServiceBusMessageDataCsvMap()
    {
        Map(m => m.MessageId).Name("MessageId");
        Map(m => m.MessageBody).Name("MessageContent");
        Map(m => m.MessageType).Constant(MessageType.ApplicationJson);
        Map(m => m.CustomProperties).Convert(args =>
        {
            var customPropertiesJson = args.Row.GetField("CustomProperties") ?? "{}";
            var customProperties = JsonSerializer.Deserialize<Dictionary<string, string>>(customPropertiesJson) ?? [];
            var messageContent = args.Row.GetField("MessageContent") ?? string.Empty;

            // Extract additional properties if needed
            if (!customProperties.ContainsKey("IsoEquipmentCode") || !customProperties.ContainsKey("UnLocationCode"))
            {
                try
                {
                    var jsonArray = JsonSerializer.Deserialize<List<JsonObject>>(messageContent);
                    if (jsonArray != null && jsonArray.Count > 0)
                    {
                        var additionalProperties = TryGetAdditionalProperties(jsonArray[0]);
                        foreach (var kvp in additionalProperties)
                        {
                            customProperties[kvp.Key] = kvp.Value;
                        }
                    }
                }
                catch
                {
                    // If parsing fails, continue with existing custom properties
                }
            }

            return [.. customProperties.Select(kvp => new CustomProperty
            {
                Key = kvp.Key,
                Value = kvp.Value
            })];
        });
    }

    private static Dictionary<string, string> TryGetAdditionalProperties(JsonObject obj)
    {
        var foundIsoEquipmentCode = obj.TryGetPropertyValue("IsoEquipmentCode", out var isoEquipmentCode)
            ? isoEquipmentCode!.ToString()
            : string.Empty;

        var foundUnLocationCode = string.Empty;
        if (obj.TryGetPropertyValue("EventLocation", out var eventLocationNode) &&
            eventLocationNode is JsonObject eventLocationObj &&
            eventLocationObj.TryGetPropertyValue("UnLocationCodeKey", out var unLocationCode))
        {
            foundUnLocationCode = unLocationCode?.ToString() ?? string.Empty;
        }

        return new Dictionary<string, string>
        {
            { "UnLocationCode", foundUnLocationCode },
            { "IsoEquipmentCode", foundIsoEquipmentCode }
        };
    }
}