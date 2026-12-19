using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(SupermarketDbContext db, IConfiguration configuration) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto request)
    {
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.Username == request.Username.Trim());
        if (user is null || !user.IsActive || string.IsNullOrEmpty(request.Password) ||
            new PasswordHasher<StaffUser>().VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Sai tài khoản, mật khẩu hoặc tài khoản đã bị khóa." });

        var key = Encoding.UTF8.GetBytes(configuration["JwtSettings:Secret"]!);
        var claims = new[] { new Claim(ClaimTypes.Name, user.Username), new Claim(ClaimTypes.Role, user.Role),
            new Claim("ver", user.TokenVersion.ToString()) };
        var token = new JwtSecurityToken(claims: claims, expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256));
        return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token), role = user.Role,
            username = user.Username, fullName = user.FullName });
    }
}

public class LoginRequestDto
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}
