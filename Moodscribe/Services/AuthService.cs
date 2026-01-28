// Services/AuthService.cs
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Moodscribe.Data;
using Moodscribe.Entities;
using Moodscribe.Models;

namespace Moodscribe.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly AuthState _authState;

    public AuthService(AppDbContext context, AuthState authState)
    {
        _context = context;
        _authState = authState;
    }

    public async Task<AuthResult> RegisterAsync(RegisterViewModel model)
    {
        try
        {
            // Check if email already exists
            if (await EmailExistsAsync(model.Email))
            {
                return AuthResult.FailureResult("An account with this email already exists");
            }

            // Check if username already exists
            if (await UsernameExistsAsync(model.Username))
            {
                return AuthResult.FailureResult("This username is already taken");
            }

            // Generate salt and hash password
            var salt = GenerateSalt();
            var passwordHash = HashPassword(model.Password, salt);

            // Create user entity
            var user = new User
            {
                Username = model.Username.ToLower().Trim(),
                FullName = model.FullName,
                Email = model.Email.ToLower().Trim(),
                PasswordHash = passwordHash,
                Salt = salt,
                PinHash = !string.IsNullOrEmpty(model.Pin) ? HashPin(model.Pin, salt) : null,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var displayModel = MapToDisplayModel(user);
            _authState.SetUser(displayModel);

            return AuthResult.SuccessResult(displayModel);
        }
        catch (Exception ex)
        {
            return AuthResult.FailureResult($"Registration failed: {ex.Message}");
        }
    }

    public async Task<AuthResult> LoginAsync(LoginViewModel model)
    {
        try
        {
            var identifier = model.EmailOrUsername.ToLower().Trim();
            
            // Find user by email or username
            var user = await _context.Users
                .FirstOrDefaultAsync(u => 
                    u.Email == identifier || 
                    u.Username == identifier);

            if (user == null)
            {
                return AuthResult.FailureResult("Invalid credentials. Please check your email/username and password.");
            }

            if (!user.IsActive)
            {
                return AuthResult.FailureResult("This account has been deactivated.");
            }

            // Verify password
            var passwordHash = HashPassword(model.Password, user.Salt);
            if (passwordHash != user.PasswordHash)
            {
                return AuthResult.FailureResult("Invalid credentials. Please check your email/username and password.");
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var displayModel = MapToDisplayModel(user);
            _authState.SetUser(displayModel);

            return AuthResult.SuccessResult(displayModel);
        }
        catch (Exception ex)
        {
            return AuthResult.FailureResult($"Login failed: {ex.Message}");
        }
    }

    public async Task<AuthResult> LoginWithPinAsync(PinLoginViewModel model)
    {
        try
        {
            var identifier = model.EmailOrUsername.ToLower().Trim();
            
            // Find user by email or username
            var user = await _context.Users
                .FirstOrDefaultAsync(u => 
                    u.Email == identifier || 
                    u.Username == identifier);

            if (user == null)
            {
                return AuthResult.FailureResult("Invalid credentials.");
            }

            if (!user.IsActive)
            {
                return AuthResult.FailureResult("This account has been deactivated.");
            }

            if (string.IsNullOrEmpty(user.PinHash))
            {
                return AuthResult.FailureResult("PIN login is not enabled for this account. Please use password login.");
            }

            // Verify PIN
            var pinHash = HashPin(model.Pin, user.Salt);
            if (pinHash != user.PinHash)
            {
                return AuthResult.FailureResult("Invalid PIN. Please try again.");
            }

            // Update last login
            user.LastLoginAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var displayModel = MapToDisplayModel(user);
            _authState.SetUser(displayModel);

            return AuthResult.SuccessResult(displayModel);
        }
        catch (Exception ex)
        {
            return AuthResult.FailureResult($"Login failed: {ex.Message}");
        }
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users
            .AnyAsync(u => u.Email == email.ToLower().Trim());
    }

    public async Task<bool> UsernameExistsAsync(string username)
    {
        return await _context.Users
            .AnyAsync(u => u.Username == username.ToLower().Trim());
    }

    public async Task<bool> UserHasPinAsync(string emailOrUsername)
    {
        var identifier = emailOrUsername.ToLower().Trim();
        var user = await _context.Users
            .FirstOrDefaultAsync(u => 
                u.Email == identifier || 
                u.Username == identifier);
        
        return user?.PinHash != null;
    }

    // Password hashing using PBKDF2
    private static string GenerateSalt()
    {
        var saltBytes = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(saltBytes);
        return Convert.ToBase64String(saltBytes);
    }

    private static string HashPassword(string password, string salt)
    {
        using var pbkdf2 = new Rfc2898DeriveBytes(
            password,
            Encoding.UTF8.GetBytes(salt),
            100000,
            HashAlgorithmName.SHA256);
        
        var hash = pbkdf2.GetBytes(32);
        return Convert.ToBase64String(hash);
    }

    private static string HashPin(string pin, string salt)
    {
        using var pbkdf2 = new Rfc2898DeriveBytes(
            pin,
            Encoding.UTF8.GetBytes(salt),
            50000,
            HashAlgorithmName.SHA256);
        
        var hash = pbkdf2.GetBytes(32);
        return Convert.ToBase64String(hash);
    }

    private static UserDisplayModel MapToDisplayModel(User user)
    {
        return new UserDisplayModel
        {
            Id = user.Id,
            Username = user.Username,
            Name = user.FullName,
            Email = user.Email,
            HasPin = !string.IsNullOrEmpty(user.PinHash),
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt
        };
    }
    
    public async Task<int?> GetPinLengthAsync(string emailOrUsername)
    {
        var identifier = emailOrUsername.ToLower().Trim();
        var user = await _context.Users
            .FirstOrDefaultAsync(u => 
                u.Email == identifier || 
                u.Username == identifier);
    
        return user?.PinLength;
    }
}