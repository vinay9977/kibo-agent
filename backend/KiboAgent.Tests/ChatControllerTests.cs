using FluentAssertions;
using Xunit;
using KiboAgent.Api.Controllers;
using KiboAgent.Api.Models;
using KiboAgent.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace KiboAgent.Tests;

public class ChatControllerTests
{
    private readonly Mock<IAgentService> _agentService = new();
    private readonly Mock<ILogger<ChatController>> _logger = new();
    private readonly ChatController _sut;

    public ChatControllerTests()
    {
        _sut = new ChatController(_agentService.Object, _logger.Object);
    }

    [Fact]
    public async Task SendMessage_WithValidRequest_ReturnsOk()
    {
        var request = new ChatRequest { Message = "Pull up order 101" };
        var expected = new ChatResponse { Text = "Here are the details.", Type = "order", ConversationId = "abc123" };

        _agentService.Setup(s => s.ProcessMessageAsync(It.IsAny<ChatRequest>()))
            .ReturnsAsync(expected);

        var result = await _sut.SendMessage(request);

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ChatResponse>().Subject;
        response.Text.Should().Be("Here are the details.");
        response.Type.Should().Be("order");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task SendMessage_WithEmptyMessage_ReturnsBadRequest(string? message)
    {
        var request = new ChatRequest { Message = message! };

        var result = await _sut.SendMessage(request);

        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task SendMessage_WhenLlmFails_Returns502()
    {
        _agentService.Setup(s => s.ProcessMessageAsync(It.IsAny<ChatRequest>()))
            .ThrowsAsync(new HttpRequestException("OpenAI is down"));

        var request = new ChatRequest { Message = "Hello" };
        var result = await _sut.SendMessage(request);

        var statusResult = result.Result.Should().BeOfType<ObjectResult>().Subject;
        statusResult.StatusCode.Should().Be(502);
    }
}
