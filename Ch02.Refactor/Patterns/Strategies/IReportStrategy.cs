namespace EduHub.Ch02.Patterns.Strategies;

/// <summary>STRATEGY: định nghĩa giao diện định dạng báo cáo có thể hoán đổi linh hoạt (OCP).</summary>
public interface IReportStrategy
{
    string Name { get; }
    string Render(IReadOnlyList<ClubStat> stats);
}
