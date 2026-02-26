using EventManagement.Api.Models;
using EventManagement.Api.Repositories;

namespace EventManagement.Api.Services;

public class RegistrationService : IRegistrationService
{
    private readonly IRegistrationRepository _registrationRepository;

    public RegistrationService(IRegistrationRepository registrationRepository)
    {
        _registrationRepository = registrationRepository;
    }

    public (int StatusCode, string? Error, Registration? Created) CreateRegistration(Guid eventId, Guid userId)
    {
        if (!_registrationRepository.EventExists(eventId))
            return (404, "Event not found.", null);

        if (!_registrationRepository.UserExists(userId))
            return (404, "User not found.", null);

        if (_registrationRepository.RegistrationExists(eventId, userId))
            return (400, "User is already registered for this event.", null);

        var reg = new Registration
        {
            EventId = eventId,
            UserId = userId
        };

        var created = _registrationRepository.CreateRegistration(reg);
        return (201, null, created);
    }
}