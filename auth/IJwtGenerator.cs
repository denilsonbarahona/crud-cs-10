namespace Course1.Auth;

public interface IJwtGenerator
{
    string GenerateToken(Guid userId, string email);
}