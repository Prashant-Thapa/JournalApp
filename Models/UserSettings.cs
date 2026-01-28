using System.ComponentModel.DataAnnotations;

namespace MauiApp1.Models;

/// <summary>
/// Stores user preferences and settings.
/// </summary>
public class UserSettings
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Hashed PIN for app security.
    /// </summary>
    public string? PinHash { get; set; }

    /// <summary>
    /// Whether PIN protection is enabled.
    /// </summary>
    public bool IsPinEnabled { get; set; } = false;

    /// <summary>
    /// Current theme: "light", "dark", or custom theme name.
    /// </summary>
    [MaxLength(50)]
    public string Theme { get; set; } = "light";

    /// <summary>
    /// Primary color for custom theming (hex format).
    /// </summary>
    [MaxLength(7)]
    public string PrimaryColor { get; set; } = "#512BD4";

    /// <summary>
    /// Secondary color for custom theming (hex format).
    /// </summary>
    [MaxLength(7)]
    public string SecondaryColor { get; set; } = "#DFD8F7";

    /// <summary>
    /// Date when the settings were last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
