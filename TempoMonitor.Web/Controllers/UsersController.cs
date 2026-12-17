using Microsoft.AspNetCore.Mvc;
using TempoMonitor.Application.DTOs.Users;
using TempoMonitor.Application.UseCases.Users;
using TempoMonitor.Web.Contracts.Users;

namespace TempoMonitor.Web.Controllers;

[ApiController]
[Route("users")]
public class UsersController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Register(
        RegisterUserRequest request,
        [FromServices] RegisterUser registerUser)
    {
        var input = new RegisterUserInput
        {
            Name = request.Name,
            Email = request.Email,
            Password = request.Password
        };

        var result = await registerUser.ExecuteAsync(input);

        if (!result.Succeeded)
        {
            return BadRequest(new { errors = result.Errors });
        }

        var response = new RegisterUserResponse
        {
            UserId = result.UserId
                ?? throw new InvalidOperationException(
                    "Successful registration must return a user ID.")
        };

        return StatusCode(StatusCodes.Status201Created, response);
    }
}