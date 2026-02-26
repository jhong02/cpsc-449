using EventManagement.Api.Data;
using EventManagement.Api.Models;

namespace EventManagement.Api.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _db;

    public UserRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public IEnumerable<User> GetUsers() => _db.Users.ToList();

    public User? GetUserById(Guid id) => _db.Users.FirstOrDefault(u => u.Id == id);

    public User CreateUser(User input)
    {
        _db.Users.Add(input);
        _db.SaveChanges();
        return input;
    }

    public User? UpdateUser(Guid id, User input)
    {
        var existing = _db.Users.FirstOrDefault(u => u.Id == id);
        if (existing is null) return null;

        existing.Name = input.Name;
        existing.Email = input.Email;

        _db.SaveChanges();
        return existing;
    }

    public bool DeleteUser(Guid id)
    {
        var existing = _db.Users.FirstOrDefault(u => u.Id == id);
        if (existing is null) return false;

        _db.Users.Remove(existing);
        _db.SaveChanges();
        return true;
    }
}