using Course1.Data;
using Course1.Models;
using Course1.Encrypt;
using Course1.Auth;
using Microsoft.EntityFrameworkCore;

public class UserService(AppDbContextSQL _db, IEncrypt encrypt, IJwtGenerator jwtGenerator) : IUserService
{
    public async Task<string> CreateUser(CreateUserDTO data)
    {
        var user = new User { Email = data.Email, Password = encrypt.Hash(data.Password) };
        _db.Add(user);
        await _db.SaveChangesAsync();
        var token = jwtGenerator.GenerateToken(user.Id, user.Email);
        return token;
    }

    public async Task<string?> GetLogin(string email, string password)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null) return null;
        var isSamePassword = encrypt.Verify(password, user.Password);
        if (!isSamePassword) return null;

        return jwtGenerator.GenerateToken(user.Id, user.Email);
    }
}