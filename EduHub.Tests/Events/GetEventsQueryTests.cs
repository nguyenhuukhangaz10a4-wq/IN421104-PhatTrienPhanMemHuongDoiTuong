using EduHub.Application.Events;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Moq;

namespace EduHub.Tests.Events;

public class GetEventsQueryTests
{
    [Fact]
    public async Task HandleAsync_NormalizesPagingAndMapsDtos()
    {
        var repo = new Mock<IEventRepository>();
        var clubId = Guid.NewGuid();
        var ev = Event.Create("AI Meetup", clubId, DateTime.UtcNow.AddDays(2), 40);

        repo.Setup(x => x.SearchAsync(clubId, "ai", 0, 100, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new[] { ev }, 1));

        var handler = new GetEventsQueryHandler(repo.Object);
        var result = await handler.HandleAsync(new GetEventsQuery(clubId, "ai", Page: -2, PageSize: 500));

        Assert.Equal(1, result.Page);
        Assert.Equal(100, result.PageSize);
        Assert.Equal(1, result.TotalCount);
        Assert.Equal(1, result.TotalPages);
        Assert.Single(result.Items);
        Assert.Equal("AI Meetup", result.Items[0].Name);
    }
}
