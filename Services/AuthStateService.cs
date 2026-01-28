namespace MauiApp1.Services;

/// <summary>
/// Singleton service to hold authentication state across the app.
/// </summary>
public class AuthStateService
{
    private bool _isAuthenticated;

    public event Action<bool>? AuthenticationStateChanged;

    public bool IsAuthenticated => _isAuthenticated;

    public void SetAuthenticated(bool authenticated)
    {
        _isAuthenticated = authenticated;
        AuthenticationStateChanged?.Invoke(_isAuthenticated);
    }
}
