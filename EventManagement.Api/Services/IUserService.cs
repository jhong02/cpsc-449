using EventManagement.Api.Models;

namespace EventManagement.Api.Services;

public interface IUserService
{
    IEnumerable<User> GetUsers();
    User? GetUserById(Guid id);
    User CreateUser(User input);
    User? UpdateUser(Guid id, User input);
    bool DeleteUser(Guid id);
}