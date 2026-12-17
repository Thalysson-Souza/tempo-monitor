using TempoMonitor.Application.Abstractions.Users;
using TempoMonitor.Application.DTOs.Users;

namespace TempoMonitor.Application.UseCases.Users;

public class RegisterUser
{
    private readonly IUserRegistrationService _registrationService;

    public RegisterUser(IUserRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    public async Task<RegisterUserResult> ExecuteAsync(
        RegisterUserInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
        {
            return new RegisterUserResult
            {
                Succeeded = false,
                Errors = ["Name is required."]
            };
        }

        if (string.IsNullOrWhiteSpace(input.Email))
        {
            return new RegisterUserResult
            {
                Succeeded = false,
                Errors = ["Email is required."]
            };
        }

        if (string.IsNullOrWhiteSpace(input.Password))
        {
            return new RegisterUserResult
            {
                Succeeded = false,
                Errors = ["Password is required."]
            };
        }

        return await _registrationService.RegisterAsync(input);
    }
}