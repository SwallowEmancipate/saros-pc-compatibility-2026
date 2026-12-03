using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace SarosPC;

/// <summary>
/// Connection state of the compatibility layer.
/// </summary>
public enum LayerState
{
    NotInitialized,
    Ready,
    Running,
    GameMissing,
    Failed
}

/// <summary>
/// Compatibility layer for Saros on Windows.
/// Validates the game folder, applies performance presets, maps a controller and starts the game.
/// The console translation itself is a documented stub.
/// </summary>
public class CompatibilityLayer
{
    private readonly ControllerManager _controllerManager = new ControllerManager();

    public LayerState State { get; private set; } = LayerState.NotInitialized;

    public string GamePath { get; private set; } = string.Empty;

    public string GameExecutablePath { get; private set; } = string.Empty;

    public PerformancePreset ActivePreset { get; private set; }

    public string ActiveControllerMapping
    {
        get { return _controllerManager.ActiveMapping; }
    }

    public string LastMessage { get; private set; } = "Layer is not initialized.";

    public bool IsInitialized
    {
        get { return State == LayerState.Ready || State == LayerState.Running; }
    }

    // TODO: implement actual console translation
    /// <summary>
    /// Initializes the layer for a game folder or a game executable.
    /// Returns false and sets a status message when the path cannot be used.
    /// </summary>
    public bool Initialize(string gamePath)
    {
        GamePath = string.Empty;
        GameExecutablePath = string.Empty;

        if (string.IsNullOrWhiteSpace(gamePath))
        {
            State = LayerState.NotInitialized;
            LastMessage = "No game folder selected.";
            return false;
        }

        string trimmed = gamePath.Trim();

        try
        {
            if (File.Exists(trimmed))
            {
                GameExecutablePath = trimmed;
                GamePath = Path.GetDirectoryName(trimmed) ?? string.Empty;
            }
            else if (Directory.Exists(trimmed))
            {
                GamePath = trimmed;
                GameExecutablePath = FindExecutable(trimmed);
            }
            else
            {
                State = LayerState.GameMissing;
                LastMessage = "The selected path does not exist.";
                return false;
            }
        }
        catch (Exception)
        {
            State = LayerState.Failed;
            LastMessage = "The selected path could not be read.";
            return false;
        }

        if (string.IsNullOrEmpty(GameExecutablePath))
        {
            State = LayerState.GameMissing;
            LastMessage = "No executable found in the selected folder.";
            return false;
        }

        State = LayerState.Ready;
        LastMessage = "Layer initialized. Translation pipeline is ready.";
        return true;
    }

    /// <summary>
    /// Applies a performance preset to the layer.
    /// </summary>
    public bool ApplyPreset(PerformancePreset preset)
    {
        if (preset == null)
        {
            LastMessage = "No preset selected.";
            return false;
        }

        ActivePreset = preset;

        // TODO: implement actual console translation of the frame pacing hint.
        LastMessage = "Preset " + preset.Name + " applied: " + preset.FramePacing + ".";
        return true;
    }

    /// <summary>
    /// Applies the controller mapping for one controller type.
    /// </summary>
    public bool ApplyControllerMapping(string controllerType)
    {
        if (!_controllerManager.ApplyMapping(controllerType))
        {
            LastMessage = "No mapping for controller type " + controllerType + ".";
            return false;
        }

        // TODO: implement actual translation of the pad report into the game input calls.
        LastMessage = "Controller mapping applied: " + _controllerManager.ActiveMapping + ".";
        return true;
    }

    /// <summary>
    /// Returns the controller profiles known to the layer.
    /// </summary>
    public List<ControllerInfo> DetectControllers()
    {
        return _controllerManager.DetectControllers();
    }

    /// <summary>
    /// Returns the mapping description for one controller type.
    /// </summary>
    public string GetMappingDescription(string controllerType)
    {
        return _controllerManager.GetMappingDescription(controllerType);
    }

    /// <summary>
    /// Starts the game executable from the initialized folder.
    /// </summary>
    public bool Launch()
    {
        if (!IsInitialized || string.IsNullOrEmpty(GameExecutablePath))
        {
            LastMessage = "Initialize the layer with a game folder before launch.";
            return false;
        }

        try
        {
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = GameExecutablePath,
                WorkingDirectory = GamePath,
                UseShellExecute = true
            };

            Process.Start(startInfo);

            State = LayerState.Running;
            LastMessage = "Launcher started " + Path.GetFileName(GameExecutablePath) + ".";
            return true;
        }
        catch (Exception)
        {
            State = LayerState.Ready;
            LastMessage = "The launcher could not start the executable.";
            return false;
        }
    }

    /// <summary>
    /// Returns a multi-line report for the status tab.
    /// </summary>
    public string GetTranslationReport()
    {
        StringBuilder report = new StringBuilder();

        report.AppendLine("Translation pipeline status");
        report.AppendLine();
        report.AppendLine("State            : " + State);
        report.AppendLine("Game folder      : " + Describe(GamePath));
        report.AppendLine("Executable       : " + Describe(GameExecutablePath));
        report.AppendLine("Preset           : " + (ActivePreset == null ? "none" : ActivePreset.Name));
        report.AppendLine("Controller       : " + ActiveControllerMapping);
        report.AppendLine();
        report.AppendLine("Stages");
        report.AppendLine("  Console call translation   : stub");
        report.AppendLine("  Audio call translation     : stub");
        report.AppendLine("  Frame pacing hints         : stub");
        report.AppendLine("  Particle budget mapping    : stub");
        report.AppendLine("  Input report translation   : stub");
        report.AppendLine();
        report.AppendLine("The layer validates the game folder, stores the selected preset and");
        report.AppendLine("maps a controller profile. It does not contain game files and it does");
        report.AppendLine("not translate console calls in this release.");

        return report.ToString();
    }

    /// <summary>
    /// Shows a path in the report, or a placeholder when the value is empty.
    /// </summary>
    private string Describe(string path)
    {
        return string.IsNullOrEmpty(path) ? "(not set)" : path;
    }

    /// <summary>
    /// Finds the game executable in a folder. The known file name is tried first,
    /// then the first executable in the folder.
    /// </summary>
    private string FindExecutable(string folder)
    {
        try
        {
            string known = Path.Combine(folder, "Saros.exe");

            if (File.Exists(known))
            {
                return known;
            }

            string[] candidates = Directory.GetFiles(folder, "*.exe", SearchOption.TopDirectoryOnly);
            Array.Sort(candidates, StringComparer.OrdinalIgnoreCase);

            return candidates.Length > 0 ? candidates[0] : string.Empty;
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }

    // TODO: implement actual console translation for the render and audio calls.
}
