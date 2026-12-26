namespace EduHub.Ch02.Notifications;

/// <summary>Abstraction gửi thông báo — mở rộng kênh mới bằng cách thêm class mới, không sửa code cũ (OCP).</summary>
public interface INotificationService
{
    void Send(string to, string message);
}
