namespace KiboAgent.Api.Models;

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;
    public string? ConversationId { get; set; }
}

public class ChatResponse
{
    public string Text { get; set; } = string.Empty;
    public string Type { get; set; } = "text"; // "text" | "order" | "confirmation"
    public Order? Order { get; set; }
    public string? PendingAction { get; set; } // For confirmation flow: "cancel:ORD-101"
    public string ConversationId { get; set; } = string.Empty;
}
