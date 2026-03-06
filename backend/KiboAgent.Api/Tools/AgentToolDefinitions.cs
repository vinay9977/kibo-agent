using System.Text.Json;

namespace KiboAgent.Api.Tools;

/// <summary>
/// Defines the OpenAI function/tool schemas for GetOrder and CancelOrder.
/// These are sent to the LLM so it knows what tools are available.
/// </summary>
public static class AgentToolDefinitions
{
    public static object[] GetToolDefinitions() => new object[]
    {
        new
        {
            type = "function",
            function = new
            {
                name = "GetOrder",
                description = "Retrieves the full details of a customer order by its order ID. " +
                              "Use this when a CSR asks to look up, pull up, find, or check an order. " +
                              "The order ID can be in formats like 'ORD-101', '101', or '#101'.",
                parameters = new
                {
                    type = "object",
                    properties = new
                    {
                        orderId = new
                        {
                            type = "string",
                            description = "The order identifier (e.g., 'ORD-101', '101', '#101')"
                        }
                    },
                    required = new[] { "orderId" }
                }
            }
        },
        new
        {
            type = "function",
            function = new
            {
                name = "CancelOrder",
                description = "Cancels a customer order. Only orders with 'Pending' status can be cancelled. " +
                              "Shipped or already cancelled orders will be rejected by the system. " +
                              "Call this tool immediately when a CSR requests a cancellation. " +
                              "Do NOT ask for confirmation yourself — the system handles confirmation automatically. " +
                              "Just call this tool with the order ID.",
                parameters = new
                {
                    type = "object",
                    properties = new
                    {
                        orderId = new
                        {
                            type = "string",
                            description = "The order identifier to cancel (e.g., 'ORD-101', '101', '#101')"
                        }
                    },
                    required = new[] { "orderId" }
                }
            }
        }
    };
}