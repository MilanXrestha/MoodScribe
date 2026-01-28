// Services/IAuthService.cs
using Moodscribe.Models;

namespace Moodscribe.Services;

public interface IAuthService
{
    Task<AuthResult> RegisterAsync(RegisterViewModel model);
    Task<AuthResult> LoginAsync(LoginViewModel model);
    Task<AuthResult> LoginWithPinAsync(PinLoginViewModel model);
    Task<bool> EmailExistsAsync(string email);
    Task<bool> UsernameExistsAsync(string username);
    Task<bool> UserHasPinAsync(string emailOrUsername);
    Task<int?> GetPinLengthAsync(string emailOrUsername);
}