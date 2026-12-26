using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

namespace Ch02.Refactor.Tests;

/// <summary>Unit test theo mẫu AAA cho 4 Design Pattern: Factory, Decorator, Strategy, Observer.</summary>
public class PatternTests
{
    private sealed class FakeLogger : IAppLogger
    {
        public List<string> Lines { get; } = new();
        public void Info(string message) => Lines.Add(message);
    }

    private sealed class SpyObserver : IEventObserver
    {
        public int CallCount { get; private set; }
        public void OnEventCreated(Event ev, Club club) => CallCount++;
    }

    // ── Factory Pattern ──

    [Theory]
    [InlineData(NotificationChannel.Email, typeof(EmailNotificationService))]
    [InlineData(NotificationChannel.Sms, typeof(SmsNotificationService))]
    [InlineData(NotificationChannel.Slack, typeof(SlackNotificationService))]
    public void Factory_Create_ReturnsExpectedNotificationService(NotificationChannel channel, Type expectedType)
    {
        // Arrange
        INotificationServiceFactory factory = new NotificationServiceFactory();

        // Act
        var service = factory.Create(channel);

        // Assert
        Assert.IsType(expectedType, service);
    }

    [Fact]
    public void Factory_Create_UnknownChannel_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        INotificationServiceFactory factory = new NotificationServiceFactory();

        // Act
        var act = () => factory.Create((NotificationChannel)99);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    // ── Decorator Pattern ──

    [Fact]
    public void Decorator_Add_LogsOperationAndDelegatesToInnerRepository()
    {
        // Arrange
        var logger = new FakeLogger();
        var innerRepo = new InMemoryClubRepository();
        IClubRepository decoratedRepo = new LoggingClubRepository(innerRepo, logger);
        var club = Club.Create("Tech Club", "mô tả");

        // Act
        decoratedRepo.Add(club);

        // Assert
        Assert.Contains(logger.Lines, line => line.Contains("Tech Club"));
        Assert.Same(club, innerRepo.GetById(club.Id));
    }

    // ── Strategy Pattern ──

    [Fact]
    public void Strategy_SameStats_RendersConsoleAndCsvFormats()
    {
        // Arrange
        var stats = new List<ClubStat> { new("Tech Club", 2, 1, 2, 1) };
        IReportStrategy consoleStrategy = new ConsoleReportStrategy();
        IReportStrategy csvStrategy = new CsvReportStrategy();

        // Act
        var consoleOutput = consoleStrategy.Render(stats);
        var csvOutput = csvStrategy.Render(stats);

        // Assert
        Assert.StartsWith("Club: Tech Club", consoleOutput);
        Assert.StartsWith("Club,Members,Events,Registered,CheckedIn", csvOutput);
        Assert.Contains("\"Tech Club\",2,1,2,1", csvOutput);
    }

    // ── Observer Pattern ──

    [Fact]
    public void Observer_CreateEvent_NotifiesAllSubscribedObservers()
    {
        // Arrange
        var clubRepo = new InMemoryClubRepository();
        var club = Club.Create("Tech Club", "mô tả");
        clubRepo.Add(club);
        var eventService = new EventService(clubRepo, new InMemoryMemberRepository(), new InMemoryEventRepository());
        var first = new SpyObserver();
        var second = new SpyObserver();
        eventService.Subscribe(first);
        eventService.Subscribe(second);

        // Act
        eventService.CreateEvent(club.Id, "Workshop SOLID", new DateTime(2026, 11, 20));

        // Assert
        Assert.Equal(1, first.CallCount);
        Assert.Equal(1, second.CallCount);
    }

    [Fact]
    public void Observer_Unsubscribe_StopsReceivingNotifications()
    {
        // Arrange
        var clubRepo = new InMemoryClubRepository();
        var club = Club.Create("Tech Club", "mô tả");
        clubRepo.Add(club);
        var eventService = new EventService(clubRepo, new InMemoryMemberRepository(), new InMemoryEventRepository());
        var spy = new SpyObserver();
        eventService.Subscribe(spy);
        eventService.Unsubscribe(spy);

        // Act
        eventService.CreateEvent(club.Id, "Workshop SOLID", new DateTime(2026, 11, 20));

        // Assert
        Assert.Equal(0, spy.CallCount);
    }
}
