using EduHub.Domain.Entities;
using EduHub.Infrastructure.Reports;
using EduHub.Infrastructure.Repositories;
using EduHub.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Tests.Infrastructure;

public class DapperReportTests
{
    [Fact]
    public async Task GetRegistrationSummaryAsync_ExcludesCancelled_AndFiltersByMinRegistered()
    {
        using var fixture = new SqliteDb();
        await fixture.Context.SeedAsync();

        var events = await fixture.Context.Events.OrderBy(e => e.Name).ToListAsync();
        var members = await fixture.Context.Members.OrderBy(m => m.StudentId).ToListAsync();

        var regRepo = new EfRegistrationRepository(fixture.Context);
        var uow = new EfUnitOfWork(fixture.Context);

        // Sự kiện đầu tiên: 2 lượt hợp lệ + 1 lượt đã hủy
        regRepo.Add(Registration.Create(members[0].Id, events[0].Id));
        regRepo.Add(Registration.Create(members[1].Id, events[0].Id));
        var cancelled = Registration.Create(members[2].Id, events[0].Id);
        cancelled.Cancel();
        regRepo.Add(cancelled);
        await uow.SaveChangesAsync();

        var reportQuery = new DapperEventReportQuery(fixture.Context);

        var allRows = await reportQuery.GetRegistrationSummaryAsync(minRegistered: 0);
        Assert.Equal(2, allRows.Count);
        Assert.Equal(events[0].Name, allRows[0].EventName);
        Assert.Equal(2, allRows[0].Registered);
        Assert.Equal(0, allRows[1].Registered);

        var filteredRows = await reportQuery.GetRegistrationSummaryAsync(minRegistered: 2);
        Assert.Single(filteredRows);
        Assert.Equal(events[0].Name, filteredRows[0].EventName);
    }
}
