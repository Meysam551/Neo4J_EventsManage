
namespace AMP.Application.Events;

public class EventNodeDto
{
    public string ClientId { get; set; } = string.Empty;
    public string Event { get; set; } = string.Empty;
    public string Trigger { get; set; } = string.Empty;
    public string ProcessName { get; set; } = string.Empty;
    public string FromChainId { get; set; } = string.Empty;
    public string ToChainId { get; set; } = string.Empty;
    public string FromType { get; set; } = string.Empty;
    public string ToType { get; set; } = string.Empty;
    public DateTime? Timestamp { get; set; } = new();
    public string FilePath { get; set; } = string.Empty;
    public string ProcessGuid { get; set; } = string.Empty;
}
