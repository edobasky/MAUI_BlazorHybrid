using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FreshVegCart.API.Data;
using FreshVegCart.API.Data.Entities;
using FreshVegCart.Shared.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FreshVegCart.API.Services
{
    public class AuthService
    {
        private readonly DataContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthService(DataContext context,IPasswordHasher<User> passwordHasher,IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public async Task<ApiResult> RegisterAsync(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
            {
                return ApiResult.Fail("Email already exists");
            }

            var user = new User
            {
                Email = dto.Email,
                Mobile = dto.Mobile,
                Name = dto.Name,
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            try
            {
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return ApiResult.Success();
            }
            catch (Exception ex)
            {
                // log the Exception
                // Send some user friendly error message to the client
                return ApiResult.Fail(ex.Message);
            }
        }

        public async Task<ApiResult<LoggedInUser>> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.UserName);
            if (user == null)
            {
                return ApiResult<LoggedInUser>.Fail("User does not exist");
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(user,user.PasswordHash, dto.Password);
            if (verificationResult != PasswordVerificationResult.Success)
            {
                return ApiResult<LoggedInUser>.Fail("Incorrect Password");
            }

            // Generate JWT Token
            var jwt = GenerateToken(user);

            var loggedInUser = new LoggedInUser(user.Id, user.Name, user.Email, jwt);
            return ApiResult<LoggedInUser>.Success(loggedInUser);   
        }

        private string GenerateToken(User user)
        {
            // Establish the claims for the User
            Claim[] claims = [
                new (ClaimTypes.NameIdentifier,user.Id.ToString()),
                new (ClaimTypes.Name,user.Name),
                new (ClaimTypes.Email,user.Email)
                ];

            // Generate the Key to use for signing
            var secretKey = _configuration.GetValue<string>("Jwt:SecretKey");
            var securityKey = System.Text.Encoding.UTF8.GetBytes(secretKey!);
            var symmetricKey = new SymmetricSecurityKey(securityKey);

            //Generate SignIn credentials with above and and algo
            var signingCreds = new SigningCredentials(symmetricKey, SecurityAlgorithms.HmacSha256);

            var expiresInMinutes = _configuration.GetValue<int>("Jwt:Issuer");
            var jwtSecurityToken = new JwtSecurityToken(
                issuer : _configuration.GetValue<string>("Jwt:ExpireInMinutes"),
                claims : claims,
                expires : DateTime.UtcNow.AddMinutes(expiresInMinutes),
                signingCredentials : signingCreds
                );

            return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
        }

    }
}
