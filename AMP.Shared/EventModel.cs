namespace AMP.Shared;

public class EventModel
{
    public string ClientId { get; set; } = string.Empty;
    public string Event { get; set; } = string.Empty;
    public string Trigger { get; set; } = string.Empty;
    public string FromChainId { get; set; } = string.Empty;
    public string ToChainId { get; set; } = string.Empty;
}
