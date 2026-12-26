namespace EduHub.Ch02.Notifications;

/// <summary>Gửi thông báo qua Email — thay thế cho chuỗi if/else Gmail/Yahoo trong ClubManager cũ.</summary>
public class EmailNotificationService : INotificationService
{
    public void Send(string to, string message) =>
        Console.WriteLine($"  [EMAIL] to {to}: {message}");
}
