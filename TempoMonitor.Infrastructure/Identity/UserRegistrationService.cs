using Microsoft.AspNetCore.Identity;
using TempoMonitor.Application.Abstractions.Users;
using TempoMonitor.Application.DTOs.Users;

namespace TempoMonitor.Infrastructure.Identity;

public class UserRegistrationService : IUserRegistrationService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserRegistrationService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<RegisterUserResult> RegisterAsync(
        RegisterUserInput input)
    {
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            Name = input.Name,
            UserName = input.Email,
            Email = input.Email
        };

        var result = await _userManager.CreateAsync(user, input.Password);

        if (!result.Succeeded)
        {
            return new RegisterUserResult
            {
                Succeeded = false,
                Errors = result.Errors
                    .Select(error => error.Description)
                    .ToArray()
            };
        }

        return new RegisterUserResult
        {
            Succeeded = true,
            UserId = user.Id
        };
    }
}