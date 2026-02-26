using EventManagement.Api.Models;
using EventManagement.Api.Repositories;

namespace EventManagement.Api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public IEnumerable<User> GetUsers() => _userRepository.GetUsers();

    public User? GetUserById(Guid id) => _userRepository.GetUserById(id);

    public User CreateUser(User input) => _userRepository.CreateUser(input);

    public User? UpdateUser(Guid id, User input) => _userRepository.UpdateUser(id, input);

    public bool DeleteUser(Guid id) => _userRepository.DeleteUser(id);
}