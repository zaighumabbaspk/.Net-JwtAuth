using JwtAuth.Data;
using JwtAuth.Dto;
using JwtAuth.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection.Metadata.Ecma335;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace JwtAuth.Services
{
    public class AuthService : IAuthService
    {
       
        

         
            private readonly IConfiguration config;
            private readonly MyDbContext _context;

            public AuthService(IConfiguration config , MyDbContext context)
            {
                this.config = config;
                _context = context;
            }

         
            public async Task<User?> RegisterAsync(UserDto request)
            {
                if (await _context.Users.AnyAsync(u => u.Username == request.Username))
                {
                    throw new Exception("User already exists.");
                }
             var user = new User
                {
                    Username = request.Username,
                    PasswordHash = new PasswordHasher<User>().HashPassword(null!, request.Password)
                };
              _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return user;
            }


            public async Task<string?> LoginAsync(UserDto request)
            {
                User? user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

                if (user == null)
                {
                    return null;
                }

                var hasher = new PasswordHasher<User>();
                var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

                if (result == PasswordVerificationResult.Failed)
                {
                    return null;
                }
                var token = new TokenResponseDto
                {
                    AccessToken = CreateToken(user),
                    RefreshToken = await RefreshTokenAsync(user)
                };
            string Token = CreateToken(user);
                return Token;
            }
            
            private async Task<String?> RefreshTokenAsync(User user)
            {
            var Random = new byte[32];

            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(Random);
            var refreshToken = Convert.ToBase64String(Random);
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.Now.AddDays(7);
            await _context.SaveChangesAsync(); 
            return refreshToken;
        }
         
        private string CreateToken(User user)
            {
            var claims = new List<Claim>
                {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Roles)
                };
                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.GetValue<string>("AppSettings:Token")!));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);
                var TokenDescription = new JwtSecurityToken(
                    issuer: config.GetValue<string>("AppSettings:Issuer"),
                    audience: config.GetValue<string>("AppSettings:Audience"),
                    claims: claims,
                    expires: DateTime.Now.AddDays(1),
                    signingCredentials: creds
                    );
                return new JwtSecurityTokenHandler().WriteToken(TokenDescription);
            }
        
    }
}
