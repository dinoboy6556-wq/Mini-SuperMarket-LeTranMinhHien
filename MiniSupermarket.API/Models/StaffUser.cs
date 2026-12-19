using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniSupermarket.API.Models;

public class StaffUser
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string Username { get; set; } = "";
    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [Required, StringLength(20)] public string Role { get; set; } = "Cashier";
    [JsonIgnore] public string PasswordHash { get; set; } = "";
    public bool IsActive { get; set; } = true;
    [JsonIgnore] public int TokenVersion { get; set; }
}
