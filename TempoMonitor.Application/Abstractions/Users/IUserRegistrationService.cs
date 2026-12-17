using TempoMonitor.Application.DTOs.Users;

namespace TempoMonitor.Application.Abstractions.Users;

public interface IUserRegistrationService
{
    Task<RegisterUserResult> RegisterAsync(RegisterUserInput input);
}