using Microsoft.AspNetCore.Mvc;
using EventManagement.Api.Models;
using EventManagement.Api.Services;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<User>> GetUsers()
    {
        var users = _userService.GetUsers();
        return Ok(users);
    }

    [HttpGet("{id:guid}")]
    public ActionResult<User> GetUserById(Guid id)
    {
        var user = _userService.GetUserById(id);
        if (user is null) return NotFound();
        return Ok(user);
    }

    [HttpPost]
    public ActionResult<User> CreateUser([FromBody] User input)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
            return BadRequest("Name is required.");

        if (string.IsNullOrWhiteSpace(input.Email))
            return BadRequest("Email is required.");

        var created = _userService.CreateUser(input);

        return CreatedAtAction(nameof(GetUserById), new { id = created.Id }, created);
    }

    // Adds the missing 204 requirement cleanly
    [HttpPut("{id:guid}")]
    public IActionResult UpdateUser(Guid id, [FromBody] User input)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
            return BadRequest("Name is required.");

        if (string.IsNullOrWhiteSpace(input.Email))
            return BadRequest("Email is required.");

        var updated = _userService.UpdateUser(id, input);
        if (updated is null) return NotFound();

        return NoContent(); // 204
    }

    [HttpDelete("{id:guid}")]
    public IActionResult DeleteUser(Guid id)
    {
        var ok = _userService.DeleteUser(id);
        if (!ok) return NotFound();

        return NoContent(); // 204
    }
}