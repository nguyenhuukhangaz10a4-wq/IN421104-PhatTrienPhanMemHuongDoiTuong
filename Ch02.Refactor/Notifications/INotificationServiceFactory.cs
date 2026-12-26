namespace EduHub.Ch02.Notifications;

/// <summary>FACTORY: nơi duy nhất biết cách khởi tạo từng loại INotificationService theo kênh.</summary>
public interface INotificationServiceFactory
{
    INotificationService Create(NotificationChannel channel);
}
