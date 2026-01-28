using MauiApp1.Models;

namespace MauiApp1.Services;

/// <summary>
/// Interface for theme and settings operations.
/// </summary>
public interface ISettingsService
{
    /// <summary>
    /// Gets the current user settings.
    /// </summary>
    Task<UserSettings> GetSettingsAsync();

    /// <summary>
    /// Updates user settings.
    /// </summary>
    Task<UserSettings> UpdateSettingsAsync(UserSettings settings);

    /// <summary>
    /// Gets the current theme.
    /// </summary>
    Task<string> GetThemeAsync();

    /// <summary>
    /// Sets the theme.
    /// </summary>
    Task SetThemeAsync(string theme);

    /// <summary>
    /// Gets custom theme colors.
    /// </summary>
    Task<(string PrimaryColor, string SecondaryColor)> GetCustomColorsAsync();

    /// <summary>
    /// Sets custom theme colors.
    /// </summary>
    Task SetCustomColorsAsync(string primaryColor, string secondaryColor);

    /// <summary>
    /// Event raised when theme changes.
    /// </summary>
    event Action<string>? ThemeChanged;
}
