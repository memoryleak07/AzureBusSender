using AzureBusSender.Models;
using System.Globalization;
using System.Text.Json;
using System.Xml;

namespace AzureBusSender.Helpers;

public static class Helpers
{
    public static bool IsValidJson(string content)
    {
        try
        {
            JsonDocument.Parse(content);
            return true;
        }
        catch  { return false; }
    }
    public static bool IsValidXml(string content)
    {
        try
        {
            var xml = new XmlDocument();
            xml.LoadXml(content);
            return true;
        }
        catch { return false; }
    }

    public static bool IsValidCsv(string content)
    {
        try
        {
            using var reader = new StringReader(content);
            using var csv = new CsvHelper.CsvReader(reader, CultureInfo.InvariantCulture);
            return csv.Read();
        }
        catch { return false; }
    }

    public static string DetectMessageType(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return (MessageType.TextPlain);
        }
        else if (IsValidJson(content))
        {
            return (MessageType.ApplicationJson);
        }
        else if (IsValidXml(content))
        {
            return (MessageType.ApplicationXml);
        }
        else if (IsValidCsv(content))
        {
            return (MessageType.TextCsv);
        }

        return (MessageType.TextPlain);
    }

    public class InvalidMessageBodyException : Exception
    {
        public InvalidMessageBodyException(string message) : base(message) { }
    }

    public static void ValidateMessageBody(string content, string messageType)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new InvalidMessageBodyException("Message body cannot be empty.");
        }
        switch (messageType)
        {
            case MessageType.ApplicationJson:
                if (!IsValidJson(content))
                {
                    throw new InvalidMessageBodyException("Message body is not valid JSON.");
                }
                break;
            case MessageType.ApplicationXml:
                if (!IsValidXml(content))
                {
                    throw new InvalidMessageBodyException("Message body is not valid XML.");
                }
                break;
            case MessageType.TextCsv:
                if (!IsValidCsv(content))
                {
                    throw new InvalidMessageBodyException("Message body is not valid CSV.");
                }
                break;
            case MessageType.TextPlain:
            default:
                break;
        }
    }
}
