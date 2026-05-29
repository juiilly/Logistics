using Logistics.Domain.Entities;

namespace Logistics.Application.Interfaces;

public interface ITeamMemberRepository
{
    Task<IReadOnlyList<TeamMember>> GetAllAsync(CancellationToken cancellationToken);
    Task<TeamMember?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<TeamMember> CreateAsync(TeamMember member, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(TeamMember member, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}

