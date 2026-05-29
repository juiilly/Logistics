using Logistics.Domain.Entities;

namespace Logistics.Application.Interfaces;

public interface IAuthRepository
{
    Task<UserAccount?> GetByEmailAsync(string email, CancellationToken cancellationToken);
}

