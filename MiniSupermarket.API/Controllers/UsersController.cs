using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/users"), Authorize(Roles = "Admin")]
public class UsersController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await db.Users.AsNoTracking().OrderBy(u => u.Username)
        .Select(u => new { u.Id, u.Username, u.FullName, u.Role, u.IsActive }).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        if (!ValidRole(request.Role)) return BadRequest(new { message = "Vai trò không hợp lệ." });
        var username = request.Username.Trim();
        if (await db.Users.AnyAsync(u => u.Username == username)) return Conflict(new { message = "Tên đăng nhập đã tồn tại." });
        var user = new StaffUser { Username = username, FullName = request.FullName.Trim(), Role = request.Role };
        user.PasswordHash = new PasswordHasher<StaffUser>().HashPassword(user, request.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return Ok(new { user.Id, user.Username, user.FullName, user.Role, user.IsActive });
    }

    [HttpPost("{id:int}/reset-password")]
    public async Task<IActionResult> ResetPassword(int id, ResetPasswordRequest request)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        user.PasswordHash = new PasswordHasher<StaffUser>().HashPassword(user, request.Password);
        user.TokenVersion++;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/toggle-lock")]
    public async Task<IActionResult> ToggleLock(int id)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return NotFound();
        if (user.Username == User.Identity?.Name) return BadRequest(new { message = "Không thể khóa tài khoản đang dùng." });
        user.IsActive = !user.IsActive;
        user.TokenVersion++;
        await db.SaveChangesAsync();
        return NoContent();
    }

    private static bool ValidRole(string role) => role is "Admin" or "Cashier" or "Warehouse";
}

public class CreateUserRequest
{
    [Required, StringLength(50, MinimumLength = 3)] public string Username { get; set; } = "";
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 6)] public string Password { get; set; } = "";
    [Required] public string Role { get; set; } = "";
}

public class ResetPasswordRequest
{
    [Required, StringLength(100, MinimumLength = 6)] public string Password { get; set; } = "";
}
