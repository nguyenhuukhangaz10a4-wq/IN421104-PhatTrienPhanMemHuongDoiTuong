using EduHub.Ch02.Patterns.Strategies;

namespace EduHub.Ch02.Services;

/// <summary>Giao diện dịch vụ thống kê và xuất báo cáo (SRP, OCP).</summary>
public interface IReportService
{
    string Generate(IReportStrategy strategy);
}
