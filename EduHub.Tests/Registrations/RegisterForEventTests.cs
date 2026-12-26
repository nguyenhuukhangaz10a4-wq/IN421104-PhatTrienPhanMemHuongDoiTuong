using EduHub.Application.Common;
using EduHub.Application.Registrations;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IRegistrationRepository> _registrations = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private RegisterForEventCommandHandler CreateHandler() =>
        new(_events.Object, _registrations.Object, _uow.Object, NullLogger<RegisterForEventCommandHandler>.Instance);

    [Fact]
    public async Task Register_Valid_AddsAndSavesOnce()
    {
        var ev = Event.Create("Workshop .NET", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), 50);
        var memberId = Guid.NewGuid();

        _events.Setup(x => x.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        _registrations.Setup(x => x.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _registrations.Setup(x => x.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _registrations.Setup(x => x.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(10);

        var dto = await CreateHandler().HandleAsync(new RegisterForEventCommand(memberId, ev.Id));

        Assert.Equal(ev.Id, dto.EventId);
        Assert.Equal(memberId, dto.MemberId);
        Assert.Equal("Pending", dto.Status);
        _registrations.Verify(x => x.Add(It.Is<Registration>(r => r.EventId == ev.Id && r.MemberId == memberId)), Times.Once);
        _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_UnknownEvent_ThrowsNotFound()
    {
        var eventId = Guid.NewGuid();
        _events.Setup(x => x.GetByIdAsync(eventId, It.IsAny<CancellationToken>())).ReturnsAsync((Event?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateHandler().HandleAsync(new RegisterForEventCommand(Guid.NewGuid(), eventId)));

        _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_UnknownMember_ThrowsNotFound()
    {
        var ev = Event.Create("Workshop .NET", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), 50);
        var memberId = Guid.NewGuid();

        _events.Setup(x => x.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        _registrations.Setup(x => x.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateHandler().HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));

        _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsConflict()
    {
        var ev = Event.Create("Workshop .NET", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), 50);
        var memberId = Guid.NewGuid();

        _events.Setup(x => x.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        _registrations.Setup(x => x.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _registrations.Setup(x => x.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(
            () => CreateHandler().HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));

        _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_WhenFull_ThrowsBusinessRule()
    {
        var ev = Event.Create("Hackathon nhỏ", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), 2);
        var memberId = Guid.NewGuid();

        _events.Setup(x => x.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        _registrations.Setup(x => x.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _registrations.Setup(x => x.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _registrations.Setup(x => x.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(2);

        var ex = await Assert.ThrowsAsync<BusinessRuleException>(
            () => CreateHandler().HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));

        Assert.Equal("Sự kiện đã đạt giới hạn.", ex.Message);
        _registrations.Verify(x => x.Add(It.IsAny<Registration>()), Times.Never);
        _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Cancel_ExistingRegistration_SetsStatusCancelledAndSaves()
    {
        var eventId = Guid.NewGuid();
        var registration = Registration.Create(Guid.NewGuid(), eventId);

        _registrations.Setup(x => x.GetAsync(eventId, registration.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(registration);

        var handler = new CancelRegistrationCommandHandler(
            _registrations.Object, _uow.Object, NullLogger<CancelRegistrationCommandHandler>.Instance);

        await handler.HandleAsync(eventId, registration.Id);

        Assert.Equal("Cancelled", registration.Status);
        _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
