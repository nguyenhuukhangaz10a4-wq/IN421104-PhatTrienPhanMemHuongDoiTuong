namespace EduHub.Ch02.Logging;

/// <summary>Abstraction cho việc ghi log (DIP — thay cho File.AppendAllText trực tiếp).</summary>
public interface IAppLogger
{
    void Info(string message);
}
