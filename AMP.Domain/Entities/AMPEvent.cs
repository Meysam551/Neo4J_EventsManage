
namespace AMP.Domain.Entities;

public class AMPEvent
{
    public string ClientId { get; set; } = string.Empty;
    public string ComputerName { get; set; } = string.Empty;
    public string ClientIp { get; set; } = string.Empty;
    public string ClientMac { get; set; } = string.Empty;

    public string ProcessGuid { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public string ProcessCmd { get; set; } = string.Empty;
    public string ProcessUser { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileSize { get; set; } = string.Empty;
    public string FileHash { get; set; } = string.Empty;

    public string EventId { get; set; } = string.Empty;
    public string Event { get; private set; } = string.Empty;
    public string Trigger { get; private set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Engine { get; set; } = string.Empty;

    public string FromChainId { get; private set; } = string.Empty;
    public string ToChainId { get; private set; } = string.Empty;
    public string FromType { get; private set; } = string.Empty;
    public string ToType { get; private set; } = string.Empty;
    public string Timestamp { get; set; } = string.Empty;

    public AMPEvent(string clientId, string eventId, string @event, string trigger, string processName, string fromChainId, string toChainId, string fromType, string toType, string @timeStamp, string filePath, string fileName)
    {
        ClientId = clientId;
        EventId = eventId;
        Event = @event;
        Trigger = trigger;
        ProcessName = processName;
        FromChainId = fromChainId;
        ToChainId = toChainId;
        FromType = fromType;
        ToType = toType;
        Timestamp = @timeStamp;
        FilePath = filePath;
        FileName = fileName;
    }

    public AMPEvent(string clientId, string processName, string @timeStamp)
    {
        ClientId = clientId;
        ProcessName = processName;
        Timestamp = @timeStamp;
    }
}
