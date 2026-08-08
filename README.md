# Unrestored Museum Loco Tracker & Consist Metrics

[![Game](https://img.shields.io/badge/Derail%20Valley-Simulator-blue.svg)](http://www.derailvalley.com/)
[![Mod Loader](https://img.shields.io/badge/Unity%20Mod%20Manager-0.27%2B-orange.svg)](https://www.nexusmods.com/site/mods/21)
[![Version](https://img.shields.io/badge/Version-1.0.0-green.svg)](https://github.com/DmytroShulha/DerailValley_mod_MuseumAndMetrics/releases)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A quality-of-life mod for **Derail Valley** that provides:
1. **Map Tracking for Unrestored Museum Locomotives** &ndash; Displays markers on the in-game map for player-spawned and museum locomotives with fast-travel destination support.
2. **Real-time Consist & Locomotive HUD Metrics** &ndash; A lightweight, compact, and fully customizable on-screen telemetry display showing train mass, length, brake diagnostics, cab controls, and resource alerts.

---

## 📸 Screenshots & Previews

### 1. In-Game Consist Telemetry HUD
| In-Game View (Corner HUD) | Telemetry Dialog Close-Up |
| :---: | :---: |
| ![In-game screen with HUD dialog in corner](docs/images/game_screen_dialog_in_corner.png) | ![Consist Metrics dialog close-up](docs/images/metrics_dialog.png) |
| *Live telemetry overlay in corner while driving.* | *Detailed breakdown: Throttle, brakes, weight, air pressure & alerts.* |

### 2. Museum Locomotive Map Tracking
| Map Markers Overview | Fast Travel Destination Interaction |
| :---: | :---: |
| ![Map showing museum locomotives](docs/images/map_showing_museum_locos.png) | ![Map showing museum locomotive fast travel](docs/images/map_showing_museum_locos_fast_travel.png) |
| *Custom `[Museum]` markers across the valley.* | *Supports map destination selection and fast travel.* |

### 3. Mod Settings & Customization
<p align="center">
  <img src="docs/images/mod_settings.png" alt="Unity Mod Manager Settings" width="600" />
  <br />
  <em>Full in-game configuration menu via Unity Mod Manager (<code>Ctrl + F10</code>).</em>
</p>

---

## ✨ Features

### 🗺️ 1. Museum Locomotive Map Tracking
* **Automatic Marker Registration**: Automatically tags player-spawned and unrestored museum locomotives as map markers (styled as Caboose/Destination markers).
* **Clear Identifiers**: Markers display model type and car ID:  
  `[Museum] {ModelName} ({CarId})` (e.g. `[Museum] DE6 (DE6-081)`, `[Museum] DH4 (DH4-023)`).
* **Fast Travel Integration**: Direct fast-travel destination support from the map.
* **Persistent Visibility**: Hooks into map rendering to prevent game culling or unstreamed cars from disappearing from the map.
* **Per-Locomotive Filters**: Individually enable or disable map tracking for specific locomotive classes:
  * **DE2** (Shunter)
  * **DH4** (Hydraulic Diesel)
  * **DE6** (Diesel-Electric)
  * **DM3** (Mechanical Diesel)
  * **S282** (Heavy Steam)
  * **S060** (Switching Steam)
  * Custom/Other locos (BE2 Microshunter, Railbus, DM1U)

---

### 📊 2. Consist & Locomotive Telemetry HUD
An on-screen telemetry console that dynamically adjusts its height based on the active metrics you choose to display:

* **Cab Control Gauges (when driving a locomotive)**:
  * 🟩 **Throttle**: Visual green progress bar showing notch status (`Trot 4/8`) or throttle percentage (`Trot 65%`).
  * 🟨 **Locomotive Brake**: Yellow progress bar displaying independent locomotive brake application.
  * 🟥 **Train Brake**: Red progress bar displaying automatic train brake application.
* **Train Dimensions**:
  * Car count & Coupler-to-coupler length in meters (`Cars: 12  |  Length: 184.2 m`).
* **Consist Mass Breakdown**:
  * Total mass, Cargo mass, and Tare/Empty mass in metric tons:  
    `Mass: 742.5 t (C: 512.0 t / T: 230.5 t)`.
* **Brake System Diagnostics**:
  * **Brake Line Continuity**: Real-time status of consist air pipe (`L: OK` or `L: CUT`).
  * **Rear Brake Pipe Pressure**: Air pressure at the very last car (`Rbp: 4.85 bar`).
  * **Handbrakes**: Number of active applied handbrakes vs. total handbrake-capable cars (`HB: 0/12`).
  * **Braked Mass %**: Effective percentage of total consist mass equipped with train brakes.
* **Safety & Hazard Alerts**:
  * ⚠️ **Resource Warnings**: Real-time alerts when locomotive fuel, water, sand, or oil are running low.
  * ☣️ **Hazmat Commodity Detection**: Warns if consist contains dangerous goods (Oil, Fuel, Chemicals, Gas, Acid, Explosives).
* **Customizable Placement**:
  * Anchor HUD to **Top-Right**, **Top-Left**, **Bottom-Right**, or **Bottom-Left**.

---

## 📥 Installation

### Method 1: Automatic via Unity Mod Manager (Recommended)
1. Install [Unity Mod Manager (UMM)](https://www.nexusmods.com/site/mods/21) for *Derail Valley*.
2. Download the latest `UnrestoredMuseumLocoTracker-vX.X.X.zip` from the [Releases](https://github.com/DmytroShulha/DerailValley_mod_MuseumAndMetrics/releases) page.
3. Open Unity Mod Manager, switch to the **Mods** tab, and drag-and-drop the `.zip` file into the window.

### Method 2: Manual Installation
1. Extract `UnrestoredMuseumLocoTracker-vX.X.X.zip`.
2. Move the `UnrestoredMuseumLocoTracker` folder to your Derail Valley mods directory:
   ```
   <Derail Valley Install Path>\Mods\UnrestoredMuseumLocoTracker\
   ```
3. Verify that the folder contains `info.json` and `DerailValleyMuseumMap.dll`.

---

## ⚙️ Configuration

Press **`Ctrl + F10`** in-game to open the Unity Mod Manager interface and expand the **Unrestored Museum Loco Tracker And Loco Metrics** menu:

| Category | Option | Default | Description |
| :--- | :--- | :---: | :--- |
| **Museum Tracking** | Show Museum Trains | `ON` | Global toggle for map tracking of museum/spawned locos. |
| | Locomotive Filters | `DE2, DH4, DE6: ON` | Select individual locomotive models to track on map. |
| **Train Metrics** | Enable On-Screen Train Metrics | `ON` | Global toggle for the telemetry HUD overlay. |
| | Cab Controls (Throttle/Brakes) | `ON` | Shows throttle, loco brake, and train brake progress bars. |
| | Cars & Length | `ON` | Shows total car count and coupler-to-coupler length. |
| | Mass Breakdown | `ON` | Displays Total, Cargo, and Tare weights in metric tons. |
| | Brake Line & Rear Pressure | `ON` | Shows brake line continuity and tail car pipe pressure. |
| | Handbrakes & Braked Mass | `ON` | Displays applied handbrake count and % braked mass. |
| | Active Locos & Resource Alerts| `ON` | Shows running engine count and low resource warnings. |
| | HUD Position | `Top Right` | Choose screen corner (Top-Left, Top-Right, Bottom-Left, Bottom-Right). |

---

## 🛠️ Building from Source

### Requirements:
* Windows OS with .NET Framework 4.8 targeting pack
* Visual Studio 2022 / JetBrains Rider / `dotnet` CLI
* Derail Valley game files (for assembly references)

### Build & Package:
A build script is included to automatically compile, stage, and package the release `.zip`:

```powershell
powershell -ExecutionPolicy Bypass -File .\package.ps1
```

The output zip file will be generated in `dist/UnrestoredMuseumLocoTracker-v1.0.0.zip`.

---

## 📜 License

Distributed under the **MIT License**. See [LICENSE](LICENSE) for more details.

---

## 👤 Author

* **DSH** &ndash; [DmytroShulha](https://github.com/DmytroShulha)
