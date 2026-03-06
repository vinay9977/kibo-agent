using FluentAssertions;
using Xunit;
using KiboAgent.Api.Services;

namespace KiboAgent.Tests;

public class ConversationManagerTests
{
    private readonly ConversationManager _sut = new();

    [Fact]
    public void GetOrCreate_WithNullId_CreatesNewConversation()
    {
        var state = _sut.GetOrCreate(null);

        state.Should().NotBeNull();
        state.Id.Should().NotBeNullOrEmpty();
        state.History.Should().BeEmpty();
        state.PendingCancelOrderId.Should().BeNull();
    }

    [Fact]
    public void GetOrCreate_WithExistingId_ReturnsSameConversation()
    {
        var first = _sut.GetOrCreate("test-conv-1");
        first.AddUserMessage("Hello");

        var second = _sut.GetOrCreate("test-conv-1");

        second.Should().BeSameAs(first);
        second.History.Should().HaveCount(1);
    }

    [Fact]
    public void Get_NonExistentId_ReturnsNull()
    {
        var result = _sut.Get("does-not-exist");
        result.Should().BeNull();
    }

    [Fact]
    public void ConversationState_TracksHistory()
    {
        var state = _sut.GetOrCreate("conv-1");

        state.AddUserMessage("Hi");
        state.AddAssistantMessage("Hello!");
        state.AddUserMessage("Look up order 101");

        state.History.Should().HaveCount(3);
        state.History[0].Role.Should().Be("user");
        state.History[1].Role.Should().Be("assistant");
        state.History[2].Content.Should().Contain("101");
    }

    [Fact]
    public void ConversationState_TracksPendingCancellation()
    {
        var state = _sut.GetOrCreate("conv-2");

        state.PendingCancelOrderId.Should().BeNull();

        state.PendingCancelOrderId = "ORD-101";
        state.PendingCancelOrderId.Should().Be("ORD-101");

        state.PendingCancelOrderId = null;
        state.PendingCancelOrderId.Should().BeNull();
    }
}
