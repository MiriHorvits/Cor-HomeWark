using _2026_10_06.Models;

namespace _2026_10_06.Services;

public sealed class InMemoryUserCore : IUserCore
{
    private readonly object _sync = new();
    private readonly List<CoreUser> _users =
    [
        new() { Id = 1, Username = "admin", Password = "1234", DisplayName = "System Admin", Role = CoreRoles.Admin },
        new() { Id = 2, Username = "pilot", Password = "1234", DisplayName = "Captain Levy", Role = CoreRoles.Pilot },
        new() { Id = 3, Username = "crew", Password = "1234", DisplayName = "Cabin Crew", Role = CoreRoles.Crew },
        new() { Id = 4, Username = "customer", Password = "1234", DisplayName = "Nofar Cohen", Role = CoreRoles.Customer }
    ];

    public CoreUser? Authenticate(string username, string password)
    {
        lock (_sync)
        {
            return _users.FirstOrDefault(user =>
                user.IsActive &&
                user.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase) &&
                user.Password == password);
        }
    }

    public IReadOnlyCollection<CoreUser> GetAll()
    {
        lock (_sync) { return _users.Select(Clone).ToList(); }
    }

    public CoreUser? GetById(int id)
    {
        lock (_sync)
        {
            return _users.FirstOrDefault(user => user.Id == id) is { } user ? Clone(user) : null;
        }
    }

    public CoreUser Create(CreateUserRequest request)
    {
        lock (_sync)
        {
            if (string.IsNullOrWhiteSpace(request.Username)) throw new ArgumentException("Username is required.");
            if (string.IsNullOrWhiteSpace(request.Password)) throw new ArgumentException("Password is required.");
            if (!CoreRoles.IsValid(request.Role)) throw new ArgumentException("Invalid role.");
            if (_users.Any(user => user.Username.Equals(request.Username.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Username already exists.");

            var user = new CoreUser
            {
                Id = _users.Count == 0 ? 1 : _users.Max(item => item.Id) + 1,
                Username = request.Username.Trim(),
                Password = request.Password,
                DisplayName = request.DisplayName.Trim(),
                Role = CoreRoles.All.First(role => role.Equals(request.Role, StringComparison.OrdinalIgnoreCase)),
                IsActive = request.IsActive
            };
            _users.Add(user);
            return Clone(user);
        }
    }

    public CoreUser? Update(int id, UpdateUserRequest request)
    {
        lock (_sync)
        {
            var user = _users.FirstOrDefault(item => item.Id == id);
            if (user is null) return null;
            if (string.IsNullOrWhiteSpace(request.Username)) throw new ArgumentException("Username is required.");
            if (!CoreRoles.IsValid(request.Role)) throw new ArgumentException("Invalid role.");
            if (_users.Any(item => item.Id != id && item.Username.Equals(request.Username.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Username already exists.");

            if (!string.IsNullOrWhiteSpace(request.Password)) user.Password = request.Password;
            user.Username = request.Username.Trim();
            user.DisplayName = request.DisplayName.Trim();
            user.Role = CoreRoles.All.First(role => role.Equals(request.Role, StringComparison.OrdinalIgnoreCase));
            user.IsActive = request.IsActive;
            return Clone(user);
        }
    }

    public bool Delete(int id)
    {
        lock (_sync)
        {
            var user = _users.FirstOrDefault(item => item.Id == id);
            return user is not null && _users.Remove(user);
        }
    }

    private static CoreUser Clone(CoreUser user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Password = user.Password,
        DisplayName = user.DisplayName,
        Role = user.Role,
        IsActive = user.IsActive
    };
}
