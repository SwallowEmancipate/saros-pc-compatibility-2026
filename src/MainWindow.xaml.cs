using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace SarosPC;

/// <summary>
/// Main window of the Saros PC compatibility layer.
/// Hosts the configuration tab and the connection status tab.
/// </summary>
public partial class MainWindow : Window
{
    private readonly CompatibilityLayer _compatibilityLayer = new CompatibilityLayer();

    private readonly PerformancePreset _presetCatalog = new PerformancePreset();

    public MainWindow()
    {
        InitializeComponent();

        List<PerformancePreset> presets = _presetCatalog.GetPresets();
        PresetComboBox.ItemsSource = presets;

        if (presets.Count > 1)
        {
            PresetComboBox.SelectedIndex = 1;
        }
        else if (presets.Count > 0)
        {
            PresetComboBox.SelectedIndex = 0;
        }

        AppendLog("Launcher started.");
        RefreshStatus();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        RefreshStatus();
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog
        {
            Title = "Select the Saros executable",
            Filter = "Game executable (*.exe)|*.exe|All files (*.*)|*.*",
            CheckFileExists = true
        };

        if (dialog.ShowDialog(this) == true)
        {
            GamePathTextBox.Text = dialog.FileName;
            AppendLog("Selected " + dialog.FileName);
            TryInitialize();
        }
    }

    private void PresetComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (PresetComboBox.SelectedItem is PerformancePreset preset)
        {
            PresetDetailsTextBlock.Text =
                preset.FramePacing + " · Particles: " + preset.ParticleDensity +
                " · Bullets: " + preset.BulletVisibility;
        }
    }

    private void ApplyPresetButton_Click(object sender, RoutedEventArgs e)
    {
        if (PresetComboBox.SelectedItem is not PerformancePreset preset)
        {
            AppendLog("Select a preset first.");
            return;
        }

        bool applied = _compatibilityLayer.ApplyPreset(preset);

        AppendLog(applied
            ? "Preset applied: " + preset.Name
            : "Preset was not applied: " + _compatibilityLayer.LastMessage);

        RefreshStatus();
    }

    private void DetectControllersButton_Click(object sender, RoutedEventArgs e)
    {
        List<ControllerInfo> controllers = _compatibilityLayer.DetectControllers();

        ControllerComboBox.ItemsSource = controllers;

        if (controllers.Count > 0)
        {
            ControllerComboBox.SelectedIndex = 0;
            ControllerStatusTextBlock.Text = controllers.Count + " controller profile(s) available.";
            AppendLog("Controller profiles loaded: " + controllers.Count);
        }
        else
        {
            ControllerStatusTextBlock.Text = "No controller profiles found.";
            AppendLog("No controller profiles found.");
        }
    }

    private void ControllerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ControllerComboBox.SelectedItem is not ControllerInfo controller)
        {
            return;
        }

        bool applied = _compatibilityLayer.ApplyControllerMapping(controller.Type);

        if (applied)
        {
            string mapping = _compatibilityLayer.GetMappingDescription(controller.Type);
            ControllerStatusTextBlock.Text = controller.Type + ": " + mapping;
            AppendLog("Mapping applied: " + controller.Type);
        }
        else
        {
            ControllerStatusTextBlock.Text = "No mapping for " + controller.Type + ".";
            AppendLog("Mapping was not applied: " + controller.Type);
        }

        RefreshStatus();
    }

    private void LaunchButton_Click(object sender, RoutedEventArgs e)
    {
        if (!_compatibilityLayer.IsInitialized)
        {
            TryInitialize();
        }

        bool started = _compatibilityLayer.Launch();

        AppendLog(started
            ? "Launch requested. " + _compatibilityLayer.LastMessage
            : "Launch failed: " + _compatibilityLayer.LastMessage);

        RefreshStatus();
    }

    private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (MainTabControl == null || e.Source != MainTabControl)
        {
            return;
        }

        if (MainTabControl.SelectedIndex == 1)
        {
            RefreshStatus();
        }
    }

    /// <summary>
    /// Sends the current text box value to the layer and reports the result.
    /// </summary>
    private void TryInitialize()
    {
        bool initialized = _compatibilityLayer.Initialize(GamePathTextBox.Text);

        AppendLog(initialized
            ? "Layer initialized: " + _compatibilityLayer.GameExecutablePath
            : "Layer not initialized: " + _compatibilityLayer.LastMessage);

        RefreshStatus();
    }

    /// <summary>
    /// Pulls the layer state into the status tab and the footer.
    /// </summary>
    private void RefreshStatus()
    {
        if (ConnectionStatusTextBlock == null)
        {
            return;
        }

        ConnectionStatusTextBlock.Text = _compatibilityLayer.State.ToString();

        if (_compatibilityLayer.ActivePreset == null)
        {
            ActivePresetTextBlock.Text = "None";
        }
        else
        {
            ActivePresetTextBlock.Text =
                _compatibilityLayer.ActivePreset.Name + " · " +
                _compatibilityLayer.ActivePreset.FramePacing;
        }

        ActiveControllerTextBlock.Text = _compatibilityLayer.ActiveControllerMapping;
        LastMessageTextBlock.Text = _compatibilityLayer.LastMessage;
        TranslationStatusTextBox.Text = _compatibilityLayer.GetTranslationReport();
    }

    /// <summary>
    /// Adds one timestamped line to the log box.
    /// </summary>
    private void AppendLog(string message)
    {
        if (LogTextBox == null)
        {
            return;
        }

        LogTextBox.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message + Environment.NewLine);
        LogTextBox.ScrollToEnd();
    }
}
