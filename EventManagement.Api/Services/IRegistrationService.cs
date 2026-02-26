using EventManagement.Api.Models;

namespace EventManagement.Api.Services;

public interface IRegistrationService
{
    (int StatusCode, string? Error, Registration? Created) CreateRegistration(Guid eventId, Guid userId);
}