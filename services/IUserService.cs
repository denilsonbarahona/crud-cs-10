using Course1.Models;
using Course1.Encrypt;

interface IUserService
{
    Task<string> CreateUser(CreateUserDTO data);
    Task<string?> GetLogin(string email, string password);
}