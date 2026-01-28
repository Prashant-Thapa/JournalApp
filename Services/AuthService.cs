using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MauiApp1.Data;

namespace MauiApp1.Services;

/// <summary>
/// Implementation of authentication and security operations.
/// </summary>
public class AuthService : IAuthService
{
    private readonly JournalDbContext _context;
    private readonly AuthStateService _authState;

    public event Action<bool>? AuthenticationStateChanged
    {
        add => _authState.AuthenticationStateChanged += value;
        remove => _authState.AuthenticationStateChanged -= value;
    }

    public bool IsAuthenticated => _authState.IsAuthenticated;

    public AuthService(JournalDbContext context, AuthStateService authState)
    {
        _context = context;
        _authState = authState;
    }

    public async Task<bool> IsPinEnabledAsync()
    {
        var settings = await _context.UserSettings.FirstOrDefaultAsync();
        return settings?.IsPinEnabled ?? false;
    }

    public async Task<bool> ValidatePinAsync(string pin)
    {
        if (string.IsNullOrEmpty(pin))
        {
            return false;
        }

        var settings = await _context.UserSettings.FirstOrDefaultAsync();
        if (settings == null || !settings.IsPinEnabled || string.IsNullOrEmpty(settings.PinHash))
        {
            return false;
        }

        var hashedPin = HashPin(pin);
        var isValid = settings.PinHash == hashedPin;

        if (isValid)
        {
            SetAuthenticated(true);
        }

        return isValid;
    }

    public async Task<bool> SetPinAsync(string pin)
    {
        if (string.IsNullOrEmpty(pin) || pin.Length < 4)
        {
            throw new ArgumentException("PIN must be at least 4 characters.");
        }

        var settings = await _context.UserSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new Models.UserSettings();
            _context.UserSettings.Add(settings);
        }

        settings.PinHash = HashPin(pin);
        settings.IsPinEnabled = true;
        settings.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        SetAuthenticated(true);

        return true;
    }

    public async Task<bool> ChangePinAsync(string oldPin, string newPin)
    {
        if (!await ValidatePinAsync(oldPin))
        {
            return false;
        }

        if (string.IsNullOrEmpty(newPin) || newPin.Length < 4)
        {
            throw new ArgumentException("New PIN must be at least 4 characters.");
        }

        var settings = await _context.UserSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            return false;
        }

        settings.PinHash = HashPin(newPin);
        settings.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemovePinAsync(string currentPin)
    {
        if (!await ValidatePinAsync(currentPin))
        {
            return false;
        }

        var settings = await _context.UserSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            return false;
        }

        settings.PinHash = null;
        settings.IsPinEnabled = false;
        settings.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        SetAuthenticated(true); // Still authenticated after removing PIN

        return true;
    }

    public void SetAuthenticated(bool authenticated)
    {
        _authState.SetAuthenticated(authenticated);
    }

    private static string HashPin(string pin)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(pin));
        return Convert.ToBase64String(hashedBytes);
    }
}
