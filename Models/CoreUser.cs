namespace _2026_10_06.Models;

public static class CoreRoles
{
    public const string Admin = "Admin";
    public const string Pilot = "Pilot";
    public const string Crew = "Crew";
    public const string Customer = "Customer";
    public static readonly string[] All = [Admin, Pilot, Crew, Customer];
    public static bool IsValid(string role) => All.Contains(role, StringComparer.OrdinalIgnoreCase);
}

public sealed class CoreUser
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = CoreRoles.Customer;
    public bool IsActive { get; set; } = true;
}

public sealed class CoreUserDto
{
    public int Id { get; init; }
    public string Username { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string Role { get; init; } = string.Empty;
    public bool IsActive { get; init; }
}

public sealed class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = CoreRoles.Customer;
    public bool IsActive { get; set; } = true;
}

public sealed class UpdateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string? Password { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = CoreRoles.Customer;
    public bool IsActive { get; set; } = true;
}

public sealed class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
