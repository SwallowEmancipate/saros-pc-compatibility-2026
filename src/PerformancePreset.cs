using System.Collections.Generic;

namespace SarosPC;

/// <summary>
/// Performance preset profile for the Saros PC compatibility layer.
/// The layer keeps one instance per quality level and exposes the list in the window.
/// </summary>
public class PerformancePreset
{
    public string Name { get; set; } = string.Empty;

    public string FramePacing { get; set; } = string.Empty;

    public string ParticleDensity { get; set; } = string.Empty;

    public string BulletVisibility { get; set; } = string.Empty;

    /// <summary>
    /// Returns the four quality presets shipped with the layer.
    /// </summary>
    public List<PerformancePreset> GetPresets()
    {
        return new List<PerformancePreset>
        {
            new PerformancePreset
            {
                Name = "Low",
                FramePacing = "30 fps cap with a locked frame time",
                ParticleDensity = "50% of the console value",
                BulletVisibility = "High contrast tracing for dense fights"
            },
            new PerformancePreset
            {
                Name = "Medium",
                FramePacing = "60 fps cap with a soft frame time",
                ParticleDensity = "75% of the console value",
                BulletVisibility = "Standard tracing with a wider trail"
            },
            new PerformancePreset
            {
                Name = "High",
                FramePacing = "60 fps target, unlocked frame time",
                ParticleDensity = "Console value",
                BulletVisibility = "Console tracing"
            },
            new PerformancePreset
            {
                Name = "Ultra",
                FramePacing = "Unlocked frame time for high refresh displays",
                ParticleDensity = "125% of the console value",
                BulletVisibility = "Thin tracing with full trail length"
            }
        };
    }

    /// <summary>
    /// Returns the preset with the requested name, or null when the name is unknown.
    /// </summary>
    public PerformancePreset GetPreset(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        foreach (PerformancePreset preset in GetPresets())
        {
            if (string.Equals(preset.Name, name.Trim(), System.StringComparison.OrdinalIgnoreCase))
            {
                return preset;
            }
        }

        return null;
    }

    /// <summary>
    /// Shows the preset name in the combo box without a custom template.
    /// </summary>
    public override string ToString()
    {
        return Name;
    }

    // TODO: add a custom preset that stores user values next to the four shipped levels.
}
