namespace Logistics.Application.Interfaces;

public interface IPasswordHasher
{
    bool Verify(string password, string hash, string salt);
}

