using EduHub.Ch02.Domain;

namespace Ch02.Refactor.Tests;

// Mẫu AAA: Arrange (chuẩn bị) - Act (thực hiện) - Assert (kiểm tra).
// Mỗi test kiểm tra một hành vi cụ thể. Đặt tên: TênMethod_TìnhHuống_KếtQuảMongĐợi.
public class DomainTests
{
    private static Event CreateSampleEvent() =>
        new()
        {
            Id = Guid.NewGuid(),
            ClubId = Guid.NewGuid(),
            Title = "Workshop SOLID",
            Date = new DateTime(2026, 11, 20)
        };

    // ── Club.Create ──

    [Fact]
    public void Club_Create_WithValidName_ReturnsClub()
    {
        // Arrange
        const string name = "Tech Club";
        const string description = "Câu lạc bộ công nghệ";

        // Act
        var club = Club.Create(name, description);

        // Assert
        Assert.NotEqual(Guid.Empty, club.Id);
        Assert.Equal(name, club.Name);
        Assert.Equal(description, club.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Club_Create_WithBlankName_ThrowsArgumentException(string invalidName)
    {
        // Arrange
        const string description = "mô tả";

        // Act
        var act = () => Club.Create(invalidName, description);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Club_Create_WithNameLongerThan100_ThrowsArgumentException()
    {
        // Arrange
        var longName = new string('a', Club.MaxNameLength + 1);

        // Act
        var act = () => Club.Create(longName, "mô tả");

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    // ── Club.HasRoom ──

    [Theory]
    [InlineData(0, true)]
    [InlineData(49, true)]
    [InlineData(50, false)]
    [InlineData(51, false)]
    public void Club_HasRoom_DependsOnMaxMembersBoundary(int currentMemberCount, bool expected)
    {
        // Arrange
        var club = Club.Create("Tech Club", "mô tả");

        // Act
        var hasRoom = club.HasRoom(currentMemberCount);

        // Assert
        Assert.Equal(expected, hasRoom);
    }

    // ── Event.Register ──

    [Fact]
    public void Event_Register_NewMember_ReturnsTrue()
    {
        // Arrange
        var ev = CreateSampleEvent();
        var memberId = Guid.NewGuid();

        // Act
        var registered = ev.Register(memberId);

        // Assert
        Assert.True(registered);
        Assert.Contains(memberId, ev.RegisteredMemberIds);
    }

    [Fact]
    public void Event_Register_SameMemberTwice_ReturnsFalse()
    {
        // Arrange
        var ev = CreateSampleEvent();
        var memberId = Guid.NewGuid();
        ev.Register(memberId);

        // Act
        var registeredAgain = ev.Register(memberId);

        // Assert
        Assert.False(registeredAgain);
        Assert.Single(ev.RegisteredMemberIds);
    }

    // ── Event.CheckIn ──

    [Fact]
    public void Event_CheckIn_RegisteredMember_RecordsCheckIn()
    {
        // Arrange
        var ev = CreateSampleEvent();
        var memberId = Guid.NewGuid();
        ev.Register(memberId);

        // Act
        ev.CheckIn(memberId);

        // Assert
        Assert.Contains(memberId, ev.CheckedInMemberIds);
    }

    [Fact]
    public void Event_CheckIn_UnregisteredMember_ThrowsInvalidOperationException()
    {
        // Arrange
        var ev = CreateSampleEvent();
        var unregisteredMemberId = Guid.NewGuid();

        // Act
        var act = () => ev.CheckIn(unregisteredMemberId);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    // ── Event.AttendanceRate ──

    [Fact]
    public void Event_AttendanceRate_WithNoRegistrations_ReturnsZero()
    {
        // Arrange
        var ev = CreateSampleEvent();

        // Act
        var rate = ev.AttendanceRate;

        // Assert
        Assert.Equal(0, rate);
    }

    [Fact]
    public void Event_AttendanceRate_OneOfTwoCheckedIn_ReturnsHalf()
    {
        // Arrange
        var ev = CreateSampleEvent();
        var memberA = Guid.NewGuid();
        var memberB = Guid.NewGuid();
        ev.Register(memberA);
        ev.Register(memberB);
        ev.CheckIn(memberA);

        // Act
        var rate = ev.AttendanceRate;

        // Assert
        Assert.Equal(0.5, rate);
    }
}
