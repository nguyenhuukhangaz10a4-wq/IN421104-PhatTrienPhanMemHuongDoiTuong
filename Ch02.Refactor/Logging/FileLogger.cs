namespace EduHub.Ch02.Logging;

/// <summary>Ghi log ra file — chuyển đổi từ ConsoleLogger sang FileLogger chỉ cần sửa ở Program.cs.</summary>
public class FileLogger : IAppLogger
{
    private readonly string _path;

    public FileLogger(string path) => _path = path;

    public void Info(string message) =>
        File.AppendAllText(_path, $"[{DateTime.Now:s}] {message}{Environment.NewLine}");
}
