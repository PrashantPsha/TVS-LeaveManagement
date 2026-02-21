namespace LeaveManagementSystem.Infrastructure.Authentication;

using LeaveManagementSystem.Application.DTOs;
using LeaveManagementSystem.Application.Interfaces;
using LeaveManagementSystem.Domain.Entities;
using LeaveManagementSystem.Domain.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

public class AuthService : IAuthService
{
  private readonly IUserRepository _userRepository;
  private readonly IConfiguration _configuration;

  public AuthService(IUserRepository userRepository, IConfiguration configuration)
  {
    _userRepository = userRepository;
    _configuration = configuration;
  }

  public async Task<LoginResponse?> LoginAsync(LoginRequest request)
  {
    var user = await _userRepository.GetUserByEmailAsync(request.Email);

    if (user == null || !BCrypt.Verify(request.Password, user.Password))
    {
      return null;
    }

    var token = GenerateJwtToken(user);

    return new LoginResponse
    {
      Token = token,
      Email = user.Email,
      FullName = user.FullName,
      Role = user.Role.ToString(),
      UserId = user.Id
    };
  }

  private string GenerateJwtToken(User user)
  {
    var jwtSettings = _configuration.GetSection("JwtSettings");
    var secretKey = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"] ?? "tvs-secret-key-that-is-for-leave-management-system  ");

    var tokenHandler = new JwtSecurityTokenHandler();
    var tokenDescriptor = new SecurityTokenDescriptor
    {
      Subject = new ClaimsIdentity(new[]
      {
   new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
   new Claim(ClaimTypes.Email, user.Email),
   new Claim(ClaimTypes.Name, user.FullName),
          new Claim(ClaimTypes.Role, user.Role.ToString())
            }),
      Expires = DateTime.UtcNow.AddHours(24),
      Issuer = jwtSettings["Issuer"] ?? "LeaveManagementSystem",
      Audience = jwtSettings["Audience"] ?? "LeaveManagementSystemUsers",
      SigningCredentials = new SigningCredentials(
      new SymmetricSecurityKey(secretKey),
        SecurityAlgorithms.HmacSha256Signature)
    };

    var token = tokenHandler.CreateToken(tokenDescriptor);
    return tokenHandler.WriteToken(token);
  }
}
