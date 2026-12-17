namespace TempoMonitor.Application.DTOs.Users;

public class RegisterUserResult
{
    public bool Succeeded { get; set; }
    public Guid? UserId { get; set; }
    public string[] Errors { get; set; } = [];
}