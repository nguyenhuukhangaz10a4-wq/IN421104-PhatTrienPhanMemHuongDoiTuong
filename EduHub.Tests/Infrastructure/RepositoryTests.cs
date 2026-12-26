using EduHub.Domain.Entities;
using EduHub.Infrastructure.Repositories;
using EduHub.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Tests.Infrastructure;

public class RepositoryTests
{
    [Fact]
    public async Task SeedAsync_IsIdempotent_AndSeedsExpectedCounts()
    {
        using var fixture = new SqliteDb();
        await fixture.Context.SeedAsync();
        await fixture.Context.SeedAsync();

        Assert.Equal(3, await fixture.Context.Clubs.CountAsync());
        Assert.Equal(2, await fixture.Context.Events.CountAsync());
        Assert.Equal(3, await fixture.Context.Members.CountAsync());
    }

    [Fact]
    public async Task ClubRepository_SearchAsync_FiltersOrdersAndPaginates()
    {
        using var fixture = new SqliteDb();
        await fixture.Context.SeedAsync();
        var repo = new EfClubRepository(fixture.Context);

        var (allPage1, totalAll) = await repo.SearchAsync(null, skip: 0, take: 2);
        Assert.Equal(3, totalAll);
        Assert.Equal(2, allPage1.Count);

        var (filtered, totalFiltered) = await repo.SearchAsync("trí tuệ", skip: 0, take: 10);
        Assert.Equal(1, totalFiltered);
        Assert.Single(filtered);
        Assert.Contains("Trí tuệ", filtered[0].Name);
    }

    [Fact]
    public async Task EventRepository_SearchAsync_FiltersByClubAndSearch()
    {
        using var fixture = new SqliteDb();
        await fixture.Context.SeedAsync();
        var firstClub = await fixture.Context.Clubs.OrderBy(c => c.Name).FirstAsync();
        var repo = new EfEventRepository(fixture.Context);

        var (items, total) = await repo.SearchAsync(null, "workshop", skip: 0, take: 10);
        Assert.Equal(1, total);
        Assert.Equal("Workshop .NET 10", items[0].Name);

        var (byClub, clubTotal) = await repo.SearchAsync(firstClub.Id, null, skip: 0, take: 10);
        Assert.All(byClub, e => Assert.Equal(firstClub.Id, e.ClubId));
        Assert.Equal(byClub.Count, clubTotal);
    }

    [Fact]
    public async Task RegistrationRepository_CountsActive_AndJoinsMember()
    {
        using var fixture = new SqliteDb();
        await fixture.Context.SeedAsync();

        var ev = await fixture.Context.Events.FirstAsync();
        var members = await fixture.Context.Members.OrderBy(m => m.StudentId).ToListAsync();

        var repo = new EfRegistrationRepository(fixture.Context);
        var uow = new EfUnitOfWork(fixture.Context);

        var reg1 = Registration.Create(members[0].Id, ev.Id);
        var reg2 = Registration.Create(members[1].Id, ev.Id);
        reg2.Cancel();

        repo.Add(reg1);
        repo.Add(reg2);
        await uow.SaveChangesAsync();

        Assert.Equal(1, await repo.CountActiveByEventIdAsync(ev.Id));
        Assert.True(await repo.ExistsAsync(members[0].Id, ev.Id));
        Assert.False(await repo.ExistsAsync(members[2].Id, ev.Id));

        var list = await repo.GetByEventAsync(ev.Id);
        Assert.Equal(2, list.Count);
        Assert.Equal(members[0].StudentId, list[0].Member.StudentId);
    }
}
