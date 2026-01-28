using Microsoft.EntityFrameworkCore;
using MauiApp1.Data;
using MauiApp1.Models;

namespace MauiApp1.Services;

/// <summary>
/// Implementation of theme and settings operations.
/// </summary>
public class SettingsService : ISettingsService
{
    private readonly JournalDbContext _context;

    public event Action<string>? ThemeChanged;

    public SettingsService(JournalDbContext context)
    {
        _context = context;
    }

    public async Task<UserSettings> GetSettingsAsync()
    {
        var settings = await _context.UserSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new UserSettings();
            _context.UserSettings.Add(settings);
            await _context.SaveChangesAsync();
        }

        return settings;
    }

    public async Task<UserSettings> UpdateSettingsAsync(UserSettings settings)
    {
        var existingSettings = await _context.UserSettings.FirstOrDefaultAsync();
        if (existingSettings == null)
        {
            _context.UserSettings.Add(settings);
        }
        else
        {
            existingSettings.Theme = settings.Theme;
            existingSettings.PrimaryColor = settings.PrimaryColor;
            existingSettings.SecondaryColor = settings.SecondaryColor;
            existingSettings.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        ThemeChanged?.Invoke(settings.Theme);

        return settings;
    }

    public async Task<string> GetThemeAsync()
    {
        var settings = await GetSettingsAsync();
        return settings.Theme;
    }

    public async Task SetThemeAsync(string theme)
    {
        var settings = await GetSettingsAsync();
        settings.Theme = theme;
        settings.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        ThemeChanged?.Invoke(theme);
    }

    public async Task<(string PrimaryColor, string SecondaryColor)> GetCustomColorsAsync()
    {
        var settings = await GetSettingsAsync();
        return (settings.PrimaryColor, settings.SecondaryColor);
    }

    public async Task SetCustomColorsAsync(string primaryColor, string secondaryColor)
    {
        var settings = await GetSettingsAsync();
        settings.PrimaryColor = primaryColor;
        settings.SecondaryColor = secondaryColor;
        settings.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        ThemeChanged?.Invoke(settings.Theme);
    }
}
