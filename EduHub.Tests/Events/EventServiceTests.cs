using EduHub.Application.Common;
using EduHub.Application.Events;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Events;

public class EventServiceTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IClubRepository> _clubs = new();
    private readonly Mock<IRegistrationRepository> _registrations = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private EventService CreateService() =>
        new(_events.Object, _clubs.Object, _registrations.Object, _uow.Object, NullLogger<EventService>.Instance);

    [Fact]
    public async Task Create_WhenClubDoesNotExist_ThrowsBusinessRule()
    {
        var clubId = Guid.NewGuid();
        _clubs.Setup(x => x.ExistsAsync(clubId, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            CreateService().CreateAsync(new CreateEventCommand("Workshop", null, clubId, null, DateTime.UtcNow.AddDays(3), 50)));

        _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_Valid_AddsAndSavesOnce()
    {
        var clubId = Guid.NewGuid();
        _clubs.Setup(x => x.ExistsAsync(clubId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var dto = await CreateService().CreateAsync(
            new CreateEventCommand("Workshop .NET", "Desc", clubId, "B101", DateTime.UtcNow.AddDays(3), 80));

        Assert.Equal("Workshop .NET", dto.Name);
        Assert.Equal(clubId, dto.ClubId);
        Assert.Equal(80, dto.Capacity);
        Assert.Equal(DateTimeKind.Utc, dto.StartTime.Kind);
        _events.Verify(x => x.Add(It.IsAny<Event>()), Times.Once);
        _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_CapacityBelowActiveRegistrations_ThrowsBusinessRule()
    {
        var ev = Event.Create("Hackathon", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), 20);
        _events.Setup(x => x.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        _registrations.Setup(x => x.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(15);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            CreateService().UpdateAsync(ev.Id, new UpdateEventCommand("Hackathon", null, null, DateTime.UtcNow.AddDays(6), 10)));

        _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetById_UnknownEvent_ThrowsNotFound()
    {
        var id = Guid.NewGuid();
        _events.Setup(x => x.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync((Event?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => CreateService().GetByIdAsync(id));
    }
}
