using Logistics.Application.Dtos;
using Logistics.Application.Interfaces;
using Logistics.Domain.Entities;

namespace Logistics.Application.Services;

public sealed class TeamMemberService(ITeamMemberRepository repository)
{
    public Task<IReadOnlyList<TeamMember>> GetAllAsync(CancellationToken cancellationToken)
    {
        return repository.GetAllAsync(cancellationToken);
    }

    public Task<TeamMember?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return repository.GetByIdAsync(id, cancellationToken);
    }

    public Task<TeamMember> CreateAsync(TeamMemberRequest request, CancellationToken cancellationToken)
    {
        return repository.CreateAsync(MapRequest(request), cancellationToken);
    }

    public Task<bool> UpdateAsync(int id, TeamMemberRequest request, CancellationToken cancellationToken)
    {
        var member = MapRequest(request);
        member.Id = id;
        return repository.UpdateAsync(member, cancellationToken);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        return repository.DeleteAsync(id, cancellationToken);
    }

    private static TeamMember MapRequest(TeamMemberRequest request)
    {
        return new TeamMember
        {
            Name = request.Name.Trim(),
            Emails = Clean(request.Emails),
            Contacts = Clean(request.Contacts),
            Addresses = Clean(request.Addresses)
        };
    }

    private static List<string> Clean(IEnumerable<string>? values)
    {
        return values?
            .Select(value => value.Trim())
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList() ?? [];
    }
}

