using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

/// <summary>Giao diện dịch vụ nghiệp vụ CLB và thành viên (SRP, DIP).</summary>
public interface IClubService
{
    Club CreateClub(string name, string description, string presidentEmail);
    Member AddMember(Guid clubId, string memberName, string email);
}
