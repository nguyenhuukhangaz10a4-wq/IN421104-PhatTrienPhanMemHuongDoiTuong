using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>Kho dữ liệu thành viên (ISP).</summary>
public interface IMemberRepository
{
    IReadOnlyList<Member> GetByClub(Guid clubId);
    Member? GetById(Guid id);
    void Add(Member member);
}
