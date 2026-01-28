// Services/AuthState.cs
using Moodscribe.Models;

namespace Moodscribe.Services;

public class AuthState
{
    public UserDisplayModel? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentUser != null;

    public event Action? OnAuthStateChanged;

    public void SetUser(UserDisplayModel? user)
    {
        CurrentUser = user;
        OnAuthStateChanged?.Invoke();
    }

    public void Logout()
    {
        CurrentUser = null;
        OnAuthStateChanged?.Invoke();
    }
}