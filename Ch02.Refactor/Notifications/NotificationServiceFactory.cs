namespace EduHub.Ch02.Notifications;

/// <summary>
/// Cài đặt Factory Pattern cho kênh thông báo.
/// Bên gọi chỉ truyền NotificationChannel và nhận về INotificationService mà không cần new class cụ thể.
/// </summary>
public class NotificationServiceFactory : INotificationServiceFactory
{
    public INotificationService Create(NotificationChannel channel) => channel switch
    {
        NotificationChannel.Email => new EmailNotificationService(),
        NotificationChannel.Sms => new SmsNotificationService(),
        NotificationChannel.Slack => new SlackNotificationService(),
        _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "Unsupported notification channel")
    };
}
