using EventManagement.Api.Data;
using EventManagement.Api.Models;

namespace EventManagement.Api.Repositories;

public class RegistrationRepository : IRegistrationRepository
{
    private readonly ApplicationDbContext _db;

    public RegistrationRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    public bool EventExists(Guid eventId) => _db.Events.Any(e => e.Id == eventId);

    public bool UserExists(Guid userId) => _db.Users.Any(u => u.Id == userId);

    public bool RegistrationExists(Guid eventId, Guid userId) =>
        _db.Registrations.Any(r => r.EventId == eventId && r.UserId == userId);

    public Registration CreateRegistration(Registration reg)
    {
        _db.Registrations.Add(reg);
        _db.SaveChanges();
        return reg;
    }
}