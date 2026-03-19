using System;
using BetApi.Models;

namespace BetApi.Services.Auth
{
    public interface IAuthService
    {
        public Task<bool> ValidateUserAsync(string username, string password);
        public Task<bool> RegisterUserAsync(string username, string password);
        public Task<User?> GetUserByUsernameAsync(string username);
        public string GenerateToken(User user);
    }
}
