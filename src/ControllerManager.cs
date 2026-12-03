using System.Collections.Generic;

namespace SarosPC;

/// <summary>
/// One controller reported by the manager.
/// </summary>
public class ControllerInfo
{
    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string Connection { get; set; } = string.Empty;

    /// <summary>
    /// Label used by the combo box in the configuration tab.
    /// </summary>
    public override string ToString()
    {
        return Name + " · " + Type + " · " + Connection;
    }
}

/// <summary>
/// Controller detection and mapping for the compatibility layer.
/// The shipped profiles cover the pads reported by the community.
/// </summary>
public class ControllerManager
{
    /// <summary>
    /// Type of the mapping that is currently active.
    /// </summary>
    public string ActiveMapping { get; private set; } = "None";

    /// <summary>
    /// Returns the controller profiles known to the layer.
    /// </summary>
    public List<ControllerInfo> DetectControllers()
    {
        // TODO: enumerate HID devices through the Windows gaming input API.
        // The list below is the set of community tested pads, so the window has
        // something to show before the device enumeration is wired in.
        return new List<ControllerInfo>
        {
            new ControllerInfo
            {
                Name = "DualSense",
                Type = "PlayStation 5",
                Connection = "USB"
            },
            new ControllerInfo
            {
                Name = "DualSense Edge",
                Type = "PlayStation 5",
                Connection = "Wireless adapter"
            },
            new ControllerInfo
            {
                Name = "Xbox Wireless Controller",
                Type = "Xbox",
                Connection = "Bluetooth"
            },
            new ControllerInfo
            {
                Name = "Generic HID Gamepad",
                Type = "Generic",
                Connection = "USB"
            }
        };
    }

    /// <summary>
    /// Applies the mapping for one controller type.
    /// </summary>
    public bool ApplyMapping(string controllerType)
    {
        if (string.IsNullOrWhiteSpace(controllerType))
        {
            return false;
        }

        string type = controllerType.Trim();

        if (string.IsNullOrEmpty(GetMappingDescription(type)))
        {
            return false;
        }

        ActiveMapping = type;
        return true;
    }

    /// <summary>
    /// Returns the short description of a mapping, or an empty string for an unknown type.
    /// </summary>
    public string GetMappingDescription(string controllerType)
    {
        if (string.IsNullOrWhiteSpace(controllerType))
        {
            return string.Empty;
        }

        // TODO: load per device profiles from a JSON file next to the executable.
        switch (controllerType.Trim())
        {
            case "PlayStation 5":
                return "Face buttons follow the console layout, triggers map to aim and fire, touch pad opens the map.";

            case "Xbox":
                return "Face buttons follow the Xbox layout, sticks map to move and look, bumpers map to the quick slots.";

            case "Generic":
                return "Standard gamepad layout with a fallback stick curve for pads without a vendor profile.";

            default:
                return string.Empty;
        }
    }

    /// <summary>
    /// Returns the mapping that the layer falls back to when nothing is applied.
    /// </summary>
    public string GetFallbackMapping()
    {
        return "Standard gamepad layout";
    }
}
