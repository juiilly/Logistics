using Logistics.Application.Dtos;
using Logistics.Application.Interfaces;

namespace Logistics.Application.Services;

public sealed class AuthService(IAuthRepository authRepository, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService)
{
    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await authRepository.GetByEmailAsync(request.Email.Trim(), cancellationToken);
        if (user is null || !user.IsActive || !passwordHasher.Verify(request.Password, user.PasswordHash, user.PasswordSalt))
        {
            return null;
        }

        var token = jwtTokenService.CreateToken(user);
        return new LoginResponse
        {
            Token = token.Token,
            ExpiresAt = token.ExpiresAt,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        };
    }
}

