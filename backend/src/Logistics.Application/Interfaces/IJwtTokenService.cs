using Logistics.Domain.Entities;

namespace Logistics.Application.Interfaces;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(UserAccount user);
}

