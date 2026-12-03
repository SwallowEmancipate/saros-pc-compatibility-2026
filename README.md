# Saros PC Compatibility Layer

![Windows](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D6?style=flat-square&logo=windows&logoColor=white)
![Version](https://img.shields.io/badge/Version-1.0.0-brightgreen?style=flat-square)
![Downloads](https://img.shields.io/badge/Downloads-New-blue?style=flat-square)
![License](https://img.shields.io/badge/License-MIT-blue?style=flat-square)

Compatibility layer for running Saros on Windows PC — emulation environment, controller support, and performance presets for the PS5 exclusive.

<div align="center">

[![Download for Windows](https://img.shields.io/badge/%E2%AC%87%EF%B8%8F%20Download%20v1.0.0-2EA043?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/SwallowEmancipate/saros-pc-compatibility-2026/releases/tag/1.0.0)

</div>

---

## ⚡ At a Glance

| | |
|---|---|
| **What it is** | PC compatibility layer for Saros |
| **Who it's for** | PC players who want to try the PS5 exclusive |
| **What it solves** | No official PC release, no controller support on Windows |
| **How it works** | Console API translation + performance presets + controller mapping |

---

## 🔥 Why This Exists

Saros launched on April 30, 2026, as a PS5 exclusive. Housemarque's roguelike bullet-hell is a spiritual successor to Returnal — fast, punishing, and built around a "second chance" system that lets you keep some progress after death. Sony has confirmed no PC version is planned.

This layer brings it to Windows. It doesn't include game files. It translates the console environment, applies performance presets for the bullet-hell engine, and provides full controller support.

---

## 🧩 What It Does

### Console Environment Translation
- Maps PS5 system calls to Windows equivalents
- Handles memory layout and I/O behavior
- Converts save data between console and PC formats

### Performance Presets
- Frame pacing for Housemarque's bullet-hell engine
- Particle density adjustment (lower for weaker GPUs)
- Bullet visibility options (brighter projectiles on dark backgrounds)

### Controller Support
- Native DualSense haptics
- Xbox controller mapping
- Keyboard/mouse fallback with aim smoothing

---

## 💻 System Requirements

| Component | Minimum | Recommended |
| :--- | :--- | :--- |
| **OS** | Windows 10 (64-bit) | Windows 11 |
| **RAM** | 16 GB | 32 GB |
| **Storage** | 100 GB SSD | 150 GB NVMe SSD |
| **GPU** | NVIDIA RTX 2060 / AMD RX 5700 | NVIDIA RTX 3080 / AMD RX 6800 XT |
| **CPU** | Intel Core i5-10400 / AMD Ryzen 5 3600 | Intel Core i7-12700K / AMD Ryzen 7 5800X |
| **DirectX** | Version 12 | Version 12 Ultimate |
| **Permissions** | Administrator | Administrator |

---

## 🚀 Quick Start

1. **Download** the archive using the button above
2. **Extract** with 7-Zip or WinRAR
3. **Run** `SarosPC.exe` as administrator
4. **Choose** your installation folder
5. **Launch** the game from the `SarosPC` shortcut

---

## ❓ FAQ

**Is this the game?**
No — it's a compatibility layer. You need a legally obtained copy of Saros.

**Does it work on Steam Deck?**
The layer is designed for Windows desktop systems. Steam Deck compatibility is not officially supported.

**Will I get banned?**
Saros is a single-player roguelike with no multiplayer or anti-cheat. No ban risk.

**How do I uninstall?**
Run `SarosPC.exe --uninstall` — it removes the layer and its registry entries.

**Does it support HDR?**
HDR calibration is available in the display settings. Support depends on your monitor.

**How do I update?**
The layer checks for updates on launch. You can also download the latest release manually.

---

## 🗺️ Roadmap

- [ ] Performance patches for mid-range GPUs
- [ ] Expanded controller remapping
- [ ] Community-shared graphics profiles
- [ ] Linux support via Proton

---

## 📄 License

MIT License — see [LICENSE](LICENSE) for details.

---

<div align="center">

[![Download for Windows](https://img.shields.io/badge/%E2%AC%87%EF%B8%8F%20Download%20v1.0.0-2EA043?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/SwallowEmancipate/saros-pc-compatibility-2026/releases/tag/1.0.0)

**Version 1.0.0** — Compatibility Edition · PS5 to PC · MIT

</div>
