using System.Collections.Concurrent;

namespace KiboAgent.Api.Services;

/// <summary>
/// Manages conversation history and pending actions (e.g., awaiting cancellation confirmation).
/// Uses in-memory storage — in production, this would use Redis or a database.
/// </summary>
public class ConversationManager
{
    private readonly ConcurrentDictionary<string, ConversationState> _conversations = new();

    public ConversationState GetOrCreate(string? conversationId)
    {
        var id = conversationId ?? Guid.NewGuid().ToString("N")[..12];
        return _conversations.GetOrAdd(id, _ => new ConversationState(id));
    }

    public ConversationState? Get(string conversationId)
    {
        _conversations.TryGetValue(conversationId, out var state);
        return state;
    }
}

public class ConversationState
{
    public string Id { get; }
    public List<MessageEntry> History { get; } = new();
    public string? PendingCancelOrderId { get; set; }

    public ConversationState(string id) => Id = id;

    public void AddUserMessage(string content)
    {
        History.Add(new MessageEntry { Role = "user", Content = content });
    }

    public void AddAssistantMessage(string content)
    {
        History.Add(new MessageEntry { Role = "assistant", Content = content });
    }
}

public class MessageEntry
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}
