using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using BCrypt.Net;
using tes_case.Models;
using tes_case.Repositories;

namespace tes_case.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repo;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository repo, IConfiguration config)
        {
            _repo = repo;
            _config = config;
        }

        public async Task<(bool Success, string? Error)> RegisterAsync(string name, string email, string password, string? phone)
        {
            var exists = await _repo.GetByEmailAsync(email);
            if (exists != null)
                return (false, "Email already registered");

            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            var user = new User
            {
                Name = name,
                Email = email,
                PhoneNumber = phone,
                PasswordHash = hash,
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };
            await _repo.AddAsync(user);
            return (true, null);
        }

        public async Task<(bool Success, string? Token, string? Error)> AuthenticateAsync(string email, string password)
        {
            var user = await _repo.GetByEmailAsync(email);
            if (user == null)
                return (false, null, "Invalid credentials");

            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return (false, null, "Invalid credentials");

            if (user.Status?.ToLower() != "active")
                return (false, null, "User inactive");

            // create token
            var jwtSection = _config.GetSection("Jwt");
            var key = _config["JWT_KEY"] 
                ?? _config["Jwt:Key"] 
                ?? throw new InvalidOperationException("JWT_KEY environment variable is required!");
            var issuer = jwtSection["Issuer"] ?? "tes_case";
            var audience = jwtSection["Audience"] ?? "tes_case_clients";
            byte[] keyBytes;
            try
            {
                keyBytes = Convert.FromBase64String(key);
            }
            catch
            {
                keyBytes = Encoding.UTF8.GetBytes(key);
            }

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] {
                    new Claim(ClaimTypes.NameIdentifier, user.Id),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, user.Name)
                }),
                Expires = DateTime.UtcNow.AddHours(6),
                Issuer = issuer,
                Audience = audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return (true, tokenString, null);
        }
    }
}
