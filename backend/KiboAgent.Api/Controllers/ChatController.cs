using KiboAgent.Api.Models;
using KiboAgent.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace KiboAgent.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IAgentService _agentService;
    private readonly ILogger<ChatController> _logger;

    public ChatController(IAgentService agentService, ILogger<ChatController> logger)
    {
        _agentService = agentService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<ChatResponse>> SendMessage([FromBody] ChatRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest(new { error = "Message cannot be empty." });

        try
        {
            var response = await _agentService.ProcessMessageAsync(request);
            return Ok(response);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "LLM API call failed");
            return StatusCode(502, new { error = "Failed to communicate with the AI service. Please try again." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error processing chat message");
            return StatusCode(500, new { error = "An unexpected error occurred." });
        }
    }
}
