# Developer Notes

## Scope

Saros PC Compatibility Layer is a read-only launcher and settings window for the
PC side of a Saros setup. It has three jobs:

- validate the game folder that the user selects,
- apply a performance preset,
- map a controller profile and start the selected executable.

The repository ships no game content, no firmware, no encryption keys, no
decryption tables and no runtime files. The layer never reads the game process,
never patches an executable and never downloads anything.

## Translation pipeline

The console translation is a documented stub. The window shows the pipeline
stages in the Status tab, and each stage reports `stub` in this release:

| Stage | Status | Planned work |
| --- | --- | --- |
| Console call translation | stub | Map the call table to a Windows runtime. |
| Audio call translation | stub | Map the audio mixer calls and the channel layout. |
| Frame pacing hints | stub | Pass the preset frame time to the render path. |
| Particle budget mapping | stub | Translate the particle density value. |
| Input report translation | stub | Translate the pad report into input calls. |

`CompatibilityLayer.Initialize(gamePath)` only checks the path, finds the
executable and sets the state. `ApplyPreset(preset)` stores the selected values.
`Launch()` calls `Process.Start` on the executable that was found. The code
does not pretend to translate anything that it cannot translate yet.

## Presets

`PerformancePreset.GetPresets()` returns four records: Low, Medium, High and
Ultra. Each record stores a frame pacing line, a particle density line and a
bullet visibility line. The numbers are community estimates for a first pass,
not measured values.

When a patch changes the rendering options, update the record that moved and add
a note to `CHANGELOG.md`. The four names stay stable because the window selects a
preset by name.

## Controllers

`ControllerManager.DetectControllers()` returns the pads that the community has
tested: DualSense, DualSense Edge, an Xbox pad and a generic HID pad. Real device
enumeration through the Windows gaming input API is a `TODO` in the source. The
list exists so the configuration tab has a working selection before the
enumeration is wired in.

`ApplyMapping(controllerType)` sets the active mapping for a controller type and
`GetMappingDescription(controllerType)` returns the short text for the window.

## Requirements for the user

The layer expects a game copy that the user has obtained legally. It does not
provide, download or reconstruct any part of the game. A run also needs a
compatible PC runtime that the user installs separately; this project only
launches the executable that is already on disk.

## Status states

- `NotInitialized` — no folder has been checked yet.
- `Ready` — the folder is valid and an executable was found.
- `Running` — `Launch()` started the executable.
- `GameMissing` — the path is missing or the folder has no executable.
- `Failed` — the path could not be read.

## Limitations

- The translation stages are stubs. A preset changes the layer state and the
  status report, not the game itself.
- The launcher starts one executable. It does not manage a runtime, a container
  or a background service.
- Community values can be wrong for a given scene. Lower the preset when the
  frame pacing is unstable.
- The game can change with a patch. A preset or a controller profile may need a
  new value after an update.

## Data policy

The repository ships no API keys, no account names and no personal data. The
window stores nothing on disk in this release; the selected path and the preset
live in memory until the window closes.
