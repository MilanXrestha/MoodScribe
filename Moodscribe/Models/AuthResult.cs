// Models/AuthResult.cs
namespace Moodscribe.Models;

public class AuthResult
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public UserDisplayModel? User { get; set; }

    public static AuthResult SuccessResult(UserDisplayModel user)
    {
        return new AuthResult { Success = true, User = user };
    }

    public static AuthResult FailureResult(string message)
    {
        return new AuthResult { Success = false, ErrorMessage = message };
    }
}