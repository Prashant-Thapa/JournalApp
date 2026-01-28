using MauiApp1.Models;

namespace MauiApp1.Services;

/// <summary>
/// Interface for authentication and security operations.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Gets whether PIN protection is enabled.
    /// </summary>
    Task<bool> IsPinEnabledAsync();

    /// <summary>
    /// Validates the entered PIN.
    /// </summary>
    Task<bool> ValidatePinAsync(string pin);

    /// <summary>
    /// Sets up a new PIN.
    /// </summary>
    Task<bool> SetPinAsync(string pin);

    /// <summary>
    /// Changes the existing PIN.
    /// </summary>
    Task<bool> ChangePinAsync(string oldPin, string newPin);

    /// <summary>
    /// Removes PIN protection.
    /// </summary>
    Task<bool> RemovePinAsync(string currentPin);

    /// <summary>
    /// Gets the current authentication state.
    /// </summary>
    bool IsAuthenticated { get; }

    /// <summary>
    /// Sets the authentication state.
    /// </summary>
    void SetAuthenticated(bool authenticated);

    /// <summary>
    /// Event raised when authentication state changes.
    /// </summary>
    event Action<bool>? AuthenticationStateChanged;
}
