using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

// ═══ Composition Root: nơi duy nhất khởi tạo (new) các class cụ thể (DIP) ═══
IAppLogger logger = new ConsoleLogger(); // Có thể đổi sang new FileLogger("club-log.txt") mà không sửa service

// Factory Pattern: chọn kênh thông báo qua enum, loại bỏ chuỗi if/else
INotificationServiceFactory notificationFactory = new NotificationServiceFactory();
INotificationService notifier = notificationFactory.Create(NotificationChannel.Email);

// Decorator Pattern: bọc InMemoryClubRepository bằng LoggingClubRepository để ghi log truy cập
IClubRepository clubRepo = new LoggingClubRepository(new InMemoryClubRepository(), logger);
IMemberRepository memberRepo = new InMemoryMemberRepository();
IEventRepository eventRepo = new InMemoryEventRepository();

// Services: phụ thuộc 100% vào interface thông qua constructor injection
IClubService clubService = new ClubService(clubRepo, memberRepo, notifier, logger);
IEventService eventService = new EventService(clubRepo, memberRepo, eventRepo);
IReportService reportService = new ReportService(clubRepo, memberRepo, eventRepo);

// ═══ 1. Nghiệp vụ CLB & Thành viên (thay cho God class ClubManager) ═══
Console.WriteLine("== 1. Tạo CLB và thêm thành viên ==");
var club = clubService.CreateClub("Tech Club", "Câu lạc bộ công nghệ", "president@gmail.com");
var memberA = clubService.AddMember(club.Id, "Nguyễn Văn A", "a@student.dthu.edu.vn");
var memberB = clubService.AddMember(club.Id, "Trần Thị B", "b@student.dthu.edu.vn");

// ═══ 2. Observer Pattern: đăng ký observer, sau đó tạo sự kiện ═══
Console.WriteLine("\n== 2. Observer: tạo sự kiện -> tự động thông báo cho các observer ==");
eventService.Subscribe(new LogNotifier(logger));
eventService.Subscribe(new EmailNotifier(memberRepo, notifier));
var ev = eventService.CreateEvent(club.Id, "Workshop SOLID", new DateTime(2026, 11, 20));
eventService.Register(ev.Id, memberA.Id);
eventService.Register(ev.Id, memberB.Id);
eventService.CheckIn(ev.Id, memberA.Id);

// ═══ 3. Strategy Pattern: cùng dữ liệu, hoán đổi định dạng Console / CSV ═══
Console.WriteLine("\n== 3. Strategy: báo cáo Console ==");
IReportStrategy consoleStrategy = new ConsoleReportStrategy();
Console.Write(reportService.Generate(consoleStrategy));

Console.WriteLine("== 3. Strategy: báo cáo CSV ==");
IReportStrategy csvStrategy = new CsvReportStrategy();
Console.Write(reportService.Generate(csvStrategy));

// ═══ 4. Factory Pattern: đổi kênh thông báo chỉ qua tham số NotificationChannel ═══
Console.WriteLine("\n== 4. Factory: tạo kênh thông báo theo yêu cầu ==");
foreach (var channel in Enum.GetValues<NotificationChannel>())
{
    notificationFactory.Create(channel).Send("a@student.dthu.edu.vn", $"Thử nghiệm kênh {channel}");
}

// ═══ 5. Kiểm tra luật nghiệp vụ Domain ═══
Console.WriteLine("\n== 5. Kiểm tra validate nghiệp vụ ==");
try
{
    clubService.CreateClub("", "mô tả", "p@gmail.com");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"  Lỗi đúng dự kiến: {ex.Message}");
}
