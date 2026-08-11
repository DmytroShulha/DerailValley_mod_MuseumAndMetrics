# Unrestored Museum Loco Tracker & Consist Metrics

[![Game](https://img.shields.io/badge/Derail%20Valley-Simulator-blue.svg)](http://www.derailvalley.com/)
[![Mod Loader](https://img.shields.io/badge/Unity%20Mod%20Manager-0.27%2B-orange.svg)](https://www.nexusmods.com/site/mods/21)
[![Version](https://img.shields.io/badge/Version-1.0.1-green.svg)](https://github.com/DmytroShulha/DerailValley_mod_MuseumAndMetrics/releases)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A quality-of-life mod for **Derail Valley** providing real-time in-memory **Museum Locomotive Map Tracking** and a customizable **Consist & Cab Telemetry HUD**.

---

## 📸 Screenshots

| Telemetry HUD (In-Game) | HUD Metrics Close-Up |
| :---: | :---: |
| ![In-game screen with HUD dialog in corner](docs/images/game_screen_dialog_in_corner.png) | ![Consist Metrics dialog close-up](docs/images/metrics_dialog.png) |

| Museum Map Markers | Fast Travel Interaction |
| :---: | :---: |
| ![Map showing museum locomotives](docs/images/map_showing_museum_locos.png) | ![Map showing museum locomotive fast travel](docs/images/map_showing_museum_locos_fast_travel.png) |

| Mod Settings (Ctrl + F10) |
| :---: |
| ![Unity Mod Manager Settings](docs/images/mod_settings.png) |

---

## ✨ Features

### 🗺️ Museum Locomotive Map Tracking
* **In-Memory Registry**: Automatically registers all unrestored museum and player-spawned locomotives in memory upon spawn.
* **Instant Toggle**: Enable/disable specific locomotive classes (DE2, DH4, DE6, DM3, S282, S060) in the settings menu with **immediate real-time map updates** (no reload needed).
* **Map Markers & Fast Travel**: Labeled `[Museum] {Model} ({ID})` with full fast-travel destination support.

### 📊 Consist & Cab Telemetry HUD
* **Cab Control Gauges**: Real-time progress bars for Throttle (with dynamic brake integration & notch display), Locomotive Brake, and Train Brake.
* **Consist Specs**: Car count, total coupler-to-coupler length, and detailed mass breakdown (Total / Cargo / Tare).
* **Brake System Diagnostics**: Air line continuity (`OK` / `CUT`), rear brake pipe pressure, applied handbrake count, and % braked mass.
* **Safety & Warnings**: Live alerts for low locomotive resources (fuel, water, sand, oil) and hazardous cargo flags.
* **Customizable Placement**: Move the HUD overlay to any screen corner (Top-Left, Top-Right, Bottom-Left, Bottom-Right).

---

## 📥 Installation

1. Install [Unity Mod Manager (UMM)](https://www.nexusmods.com/site/mods/21) for *Derail Valley*.
2. Download the latest `UnrestoredMuseumLocoTracker-vX.X.X.zip` from [Releases](https://github.com/DmytroShulha/DerailValley_mod_MuseumAndMetrics/releases).
3. Drag and drop the `.zip` file into the UMM **Mods** tab.

*Or extract the folder directly into `<Derail Valley Install Path>\Mods\UnrestoredMuseumLocoTracker\`.*

---

## ⚙️ Configuration

Press **`Ctrl + F10`** in-game to open Unity Mod Manager settings:

| Setting | Description |
| :--- | :--- |
| **Show Museum Trains** | Master toggle for map tracking of museum locomotives. |
| **Loco Filters (DE2, DH4, DE6, etc.)** | Select which locomotive models to display on the map in real-time. |
| **Enable On-Screen Train Metrics** | Toggle the telemetry HUD overlay. |
| **Cab & Consist Metrics** | Toggle individual telemetry elements (Throttle, Brakes, Mass, Length, Pressure, etc.). |
| **HUD Position** | Choose screen corner (Top-Left, Top-Right, Bottom-Left, Bottom-Right). |

---

## 🛠️ Build

```powershell
powershell -ExecutionPolicy Bypass -File .\package.ps1
```
Output package is created in `dist/UnrestoredMuseumLocoTracker-v1.0.1.zip`.

---

## 📜 License

Distributed under the [MIT License](LICENSE).
