using _2026_10_06.Models;

namespace _2026_10_06.Services;

public interface IUserCore
{
    CoreUser? Authenticate(string username, string password);
    IReadOnlyCollection<CoreUser> GetAll();
    CoreUser? GetById(int id);
    CoreUser Create(CreateUserRequest request);
    CoreUser? Update(int id, UpdateUserRequest request);
    bool Delete(int id);
}
