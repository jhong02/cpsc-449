using Microsoft.AspNetCore.Mvc;
using EventManagement.Api.Models;
using EventManagement.Api.Services;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/events/{id:guid}/registrations")]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpPost]
    public ActionResult<Registration> CreateRegistration(Guid id, [FromBody] Registration input)
    {
        // body should at least include UserId
        if (input.UserId == Guid.Empty)
            return BadRequest("UserId is required.");

        var (status, error, created) = _registrationService.CreateRegistration(id, input.UserId);

        if (status == 404) return NotFound(error);
        if (status == 400) return BadRequest(error);

        return Created($"/api/events/{id}/registrations/{created!.Id}", created);
    }
}