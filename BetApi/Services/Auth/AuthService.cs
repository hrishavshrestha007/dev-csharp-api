using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BetApi.Data;
using BetApi.Models;
using BetApi.Models.Config;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace BetApi.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly DevDbContext _context;
        private readonly JwtSetting _jwtSettings;
        private readonly PasswordHasher<User> _passwordHasher;
        
        public AuthService(DevDbContext context, JwtSetting jwtSettings)
        {
            _context = context;
            _jwtSettings = jwtSettings;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            var user = await _context.Users
                .SingleOrDefaultAsync(user => user.Username == username);

            if (user == null)
            {
                return false;
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                password
            );

            return verificationResult == PasswordVerificationResult.Success;
        }

        public async Task<bool> RegisterUserAsync(string username, string password)
        {
            var usernameExists = await _context.Users
                .AnyAsync(user => user.Username == username);

            if (usernameExists)
            {
                return false;
            }

            var user = new User
            {
                Username = username
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _context.Users
                .SingleOrDefaultAsync(user => user.Username == username);
        }

        public string GenerateToken(User user)
        {
            // Create the claims to store inside the token
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // Convert the secret key text into bytes and build a signing key
            var secretKeyBytes = Encoding.UTF8.GetBytes(_jwtSettings.SecretKey);
            var securityKey = new SymmetricSecurityKey(secretKeyBytes);

            // Choose the signing algorithm used to sign the token
            var signingCredentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            // Decide when the token should expire
            var expiryTime = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes);

            // Build the JWT token object
            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: expiryTime,
                signingCredentials: signingCredentials
            );

            // Convert the token object into a string that can be returned to the client
            var tokenHandler = new JwtSecurityTokenHandler();
            return tokenHandler.WriteToken(token);
        }
    }
}
