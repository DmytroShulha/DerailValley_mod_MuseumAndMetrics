# Derail Valley Museum Map - Developer Reference Manual

This document provides a comprehensive technical overview of the **DerailValleyMuseumMap** mod for *Derail Valley*. It details the runtime lifecycle, API architecture, Harmony patching strategy, consist calculation algorithms, and development configuration.

---

## 1. System Architecture & Lifecycle

The mod integrates into *Derail Valley* via **Unity Mod Manager (UMM)** and hooks into critical game components using the **Harmony** patching framework. 

```
+-------------------------------------------------------+
|                Unity Mod Manager (UMM)                |
+--------------------------+----------------------------+
                           | Loads assembly
                           v
+--------------------------+----------------------------+
|        DerailValleyMuseumMap.Main.Load(...)           |
+--------------------------+----------------------------+
                           |
            +--------------+--------------+
            |                             |
            v                             v
+-----------+------------+   +------------+-------------+
|    Harmony Patches     |   |   HUDOverlay GameObject  |
|  (Patch Executing      |   |  - persistent            |
|   Assembly)            |   |  - DontDestroyOnLoad     |
+-----------+------------+   +------------+-------------+
            |                             |
            | Hook events                 | OnGUI Unity loop
            v                             v
+-----------+------------+   +------------+-------------+
|  Museum Locomotive    |   | Consist Metrics HUD      |
|  Tracking on Map       |   | - TrainCalculator parses |
|                        |   |   active Trainset        |
+------------------------+   +--------------------------+
```

### Bootstrap & Execution Flow
1. **Load Phase**: `Main.Load` is executed when UMM initializes. It binds GUI callbacks (`OnToggle`, `OnGUI`, `OnSaveGUI`), spins up a Harmony instance, and applies all patches.
2. **HUD Instantiation**: A persistent Unity `GameObject` (`DVMM_HUDOverlay`) is instantiated at startup and bound to the custom `HUDOverlay` MonoBehaviour component. This object is marked with `DontDestroyOnLoad` to persist across scene changes.
3. **Gameplay Update Loop**:
   - The `HUDOverlay` runs its `OnGUI` loop. If enabled, it grabs the player's active train car (`PlayerManager.Car`) and delegates statistics processing to `TrainCalculator`.
   - The Harmony patches intercept train car spawning (`TrainCar.Start`) and map refresh events to inject the locomotive tracking logic.

---

## 2. API & Component Reference

### Namespace: `DerailValleyMuseumMap`

### `Main` (static class)
Serves as the bootstrap coordinator and configuration hub for the mod. Located in [Main.cs](file:///c:/Users/dmytr/source/repos/DerailValleyMuseumMap/DerailValleyMuseumMap/Main.cs).
* **Fields**:
  * `public static UnityModManager.ModEntry Mod`: Reference to the loaded UMM mod entry object.
  * `public static Settings Settings`: Active mod configuration settings instance.
  * `public static bool Enabled`: Tracks whether the mod is toggled on or off in the UMM menu.
  * `private static GameObject hudObject`: Holds the reference to the persistent HUD game object.
* **Methods**:
  * `public static bool Load(UnityModManager.ModEntry modEntry)`: Entry point. Bootstraps settings, initializes Harmony patches, spawns the HUD `GameObject`, and logs status. Returns `true` if successful.
  * `private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)`: Handles enabling/disabling the mod dynamically via the UMM GUI.
  * `private static void OnGUI(UnityModManager.ModEntry modEntry)`: Draws the mod configuration toggles in UMM's settings panel.
  * `private static void OnSaveGUI(UnityModManager.ModEntry modEntry)`: Serializes user configurations to settings file.

### `Settings` (class)
Extends `UnityModManager.ModSettings` to handle XML-based configuration serialization. Located in [Settings.cs](file:///c:/Users/dmytr/source/repos/DerailValleyMuseumMap/DerailValleyMuseumMap/Settings.cs).
* **Enums**:
  * `public enum HUDPosition`: Defines target corner positions for HUD rendering (`TopLeft`, `TopRight`, `BottomLeft`, `BottomRight`).
* **Fields**:
  * `public bool enableMuseumMapTracker = true`: Toggles the locomotive map tracking feature globally.
  * `public bool trackDE2 = true`: Filter to track DE2 shunter locomotives on the map.
  * `public bool trackS282 = false`: Filter to track S282 steam locomotives on the map.
  * `public bool trackS060 = false`: Filter to track S060 steam locomotives on the map.
  * `public bool trackDM3 = false`: Filter to track DM3 mechanical diesel locomotives on the map.
  * `public bool trackDH4 = true`: Filter to track DH4 hydraulic diesel locomotives on the map.
  * `public bool trackDE6 = true`: Filter to track DE6 diesel-electric locomotives on the map.
  * `public bool enableTrainStatsOverlay = true`: Toggles the on-screen consist metrics HUD globally.
  * `public bool showCars = true`: Toggles rendering of car and axle counts on the HUD.
  * `public bool showLength = true`: Toggles rendering of coupler-to-coupler length on the HUD.
  * `public bool showMass = true`: Toggles rendering of mass breakdown (total, cargo, and tare) on the HUD.
  * `public bool showHandbrake = true`: Toggles rendering of applied handbrake count on the HUD.
  * `public bool showBrakedMass = true`: Toggles rendering of active braking percentage on the HUD.
  * `public bool showBrakeLine = true`: Toggles rendering of brake line continuity status.
  * `public bool showRearPressure = true`: Toggles rendering of tail-car pipe pressure.
  * `public bool showActiveLocos = true`: Toggles rendering of running locomotive counts.
  * `public bool showResourceAlerts = true`: Toggles rendering of low resource warnings on locomotives.
  * `public bool showThrottle = true`: Toggles rendering of throttle level.
  * `public bool showLocoBrake = true`: Toggles rendering of independent locomotive brake level.
  * `public bool showTrainBrake = true`: Toggles rendering of automatic train brake level.
  * `public HUDPosition hudPosition = HUDPosition.TopRight`: Corner position layout choice for HUD overlay console.
* **Methods**:
  * `public override void Save(UnityModManager.ModEntry modEntry)`: Triggers serialization of the configuration properties.

### `ExtendedTrainStats` (struct)
Data structure storing computed metrics for a given consist (`Trainset`). Located in [TrainCalculator.cs](file:///c:/Users/dmytr/source/repos/DerailValleyMuseumMap/DerailValleyMuseumMap/TrainCalculator.cs).
```csharp
public struct ExtendedTrainStats
{
    public int CarCount;               // Number of cars in the train set
    public int AxleCount;              // Cumulative axle count
    public float TotalMassKg;          // Total consist mass in Kilograms
    public float TotalMassTons;        // Total consist mass in Metric Tons
    public float TareMassTons;         // Empty consist mass in Metric Tons
    public float CargoMassTons;         // Cargo-only mass in Metric Tons
    public float TotalLengthMeters;    // Total coupler-to-coupler length
    public int HandbrakesSetCount;     // Number of active/applied handbrakes
    public int TotalHandbrakesCount;   // Number of handbrake-capable cars
    public float BrakedMassTons;       // Mass of cars connected to the active brake line (and not cut out)
    public float BrakedPercentage;     // Percentage of total mass that is braked
    public int HazmatCarCount;         // Number of cars carrying dangerous goods
    public bool IsBrakeLineComplete;   // True if consist brake line is contiguous
    public float RearBrakePipePressure;// Brake pipe pressure (bar) at tail car
    public int ActiveLocoCount;        // Number of active running locomotives
    public List<string> LowResourceWarnings; // Low resource warning text list
    public bool HasActiveControls;     // True if player is inside a locomotive cab
    public float ThrottleValue;        // Current throttle value (0.0 to 1.0)
    public bool IsThrottleNotched;     // True if throttle lever uses notch steps
    public float ThrottleNotchCount;   // Number of notches on the throttle lever
    public bool HasDynamicBrake;       // True if locomotive has dynamic brake control
    public float DynamicBrakeValue;    // Current dynamic brake value (0.0 to 1.0)
    public bool IsDynamicBrakeNotched; // True if dynamic brake lever uses notch steps
    public float DynamicBrakeNotchCount;// Number of notches on the dynamic brake lever
    public float LocoBrakeValue;       // Independent brake value (0.0 to 1.0)
    public float TrainBrakeValue;      // Train brake value (0.0 to 1.0)
}
```

### `TrainCalculator` (static class)
Handles the mathematical extraction and processing of train consist metrics. Located in [TrainCalculator.cs](file:///c:/Users/dmytr/source/repos/DerailValleyMuseumMap/DerailValleyMuseumMap/TrainCalculator.cs).
* **Methods**:
  * `public static ExtendedTrainStats CalculateSetStats(Trainset trainset)`: Iterates through each `TrainCar` inside a `Trainset` to compute the values of `ExtendedTrainStats`.
  * `private static bool IsHazmatCargo(CargoType cargo)`: Utility method executing a case-insensitive string check against cargo enums to identify hazardous commodities.
  
#### Cargo Mass Estimation & Fallback Rules
```csharp
float totalCarMassKg = car.massController != null ? car.massController.TotalMass : 0f;
float emptyCarMassKg = car.carLivery != null && car.carLivery.parentType != null ? car.carLivery.parentType.mass : totalCarMassKg;

// Fallback logic for uninitialized controllers
if (totalCarMassKg <= 0f) totalCarMassKg = emptyCarMassKg;

float cargoMassKg = Math.Max(0f, totalCarMassKg - emptyCarMassKg);
```

#### Hazmat Commodity Match Phrases
Matches cargo containing the following substrings:
* `Hazmat`, `Oil`, `Fuel`, `Chemical`, `Explosive`, `Gas`, `Acid`

### `HUDOverlay` (class)
Unity script managing the rendering of the on-screen telemetry console. Inherits `MonoBehaviour`. Located in [HUDOverlay.cs](file:///c:/Users/dmytr/source/repos/DerailValleyMuseumMap/DerailValleyMuseumMap/HUDOverlay.cs).
* **Methods**:
  * `private void OnGUI()`: Runs on the Unity GUI layout step.
    * Checks if the overlay configuration is enabled, the game is running (`Application.isPlaying`), and the player is currently driving or inside a car (`PlayerManager.Car != null`).
    * Obtains stats from `TrainCalculator` and draws a UI Box anchored to the configured screen corner (`TopLeft`, `TopRight`, `BottomLeft`, `BottomRight` via `Settings.hudPosition`). The box dimensions (`width: 250f`, dynamic `height: 30f + lineCount * 22f`) adapt automatically based on which metrics are enabled.
    * Renders enabled metrics:
      * **Consist Metrics Title**: Integrates active running locomotive count (e.g. `Consist Metrics (2)`) if `showActiveLocos` is true and locomotives are active.
      * **Throttle / Dynamic Brake level** with dynamic progress bar - if `showThrottle` is true and player is inside a locomotive cab. Displays dynamic brake in **blue** (`DynB X/Y` or `DynB X%`) when applied (`DynamicBrakeValue > 0.01`), or throttle in **green** (`Trot X/Y` or `Trot X%`) when accelerating/idle.
      * **Locomotive (independent) brake level** with yellow progress bar - if `showLocoBrake` is true and player is inside a locomotive cab.
      * **Train brake level** with red progress bar - if `showTrainBrake` is true and player is inside a locomotive cab.
      * **Consist size & Length** combined in a single line (e.g. `Cars: 2  |  Length: 20.4 m`) - based on `showCars` and `showLength`.
      * **Mass, Cargo, and Tare** combined in a single line (e.g. `Mass: 112.1 t (C: 60.0 t / T: 52.1 t)`) - if `showMass` is true.
      * **Brakes status group** combined in a single line (e.g. `B: L: OK  |  Rbp: 4.85 bar  |  HB: 0/2`) - based on `showBrakeLine`, `showRearPressure`, and `showHandbrake`.
      * **Effective train braking percentage** (e.g. `Braked Mass: 27%`) - if `showBrakedMass` is true.
      * **Low resource warning alerts** (orange text with ⚠️) - if `showResourceAlerts` is true.
      * **Active Hazmat warning** (colored **yellow** if `HazmatCarCount > 0`).
  * `private void DrawControlBar(string label, float value, Color color, string valueText = null)`: Draws a custom progress bar featuring a 1px high-contrast outline border and a colored fill proportioned to the control value (`Mathf.Clamp01(value)`).

---

## 3. Harmony Patch Reference

All patches are implemented inside `MuseumLocoTrackerPatch` using static nested classes decorated with `[HarmonyPatch]`.

### Tracking Registry
* `private static readonly HashSet<TrainCar> TrackedLocos = new HashSet<TrainCar>();`
Keeps a persistent registry of all stream-loaded museum locomotives in memory (`playerSpawnedCar == true` and powered loco type), independent of user display settings.

---

### Patch 1: `TrainCar.Start` (Postfix)
* **Target Method**: `void Start()` on `TrainCar`
* **Trigger Point**: Fired when a train car game object is fully initialized in the active game stream.
* **Logic Flow**:
  1. Evaluates eligibility using `IsMuseumLocomotive(TrainCar)`.
     * Conditions to track:
       * **Must be player-spawned**: `car.playerSpawnedCar == true`.
       * **Must be a powered locomotive**: Excludes non-loco rolling stock, freight cars, `Tender` instances, and the `LocoDE6Slug` booster unit.
       * Powered locomotive identification enums: `LocoShunter` (DE2), `LocoSteamHeavy` (S282), `LocoS060` (S060), `LocoRailbus`, `LocoDM1U`, `LocoDiesel` (DE6), `LocoDH4`, `LocoDM3`, `LocoMicroshunter` (BE2).
  2. If eligible, runs `RegisterLocomotive(TrainCar)`:
     * Adds the car instance to the `TrackedLocos` registry.
     * Attaches a `DynamicFastTravelDestination` component if not already present.
     * Re-targets the marker style to `FastTravelDestination.MarkerType.Caboose`.
     * Updates the map title to `[Museum] {ModelName} ({CarId})` (e.g. `[Museum] DE6 (DE6-081)`).
     * Evaluates `ShouldDrawLocomotive(TrainCar)` and updates marker visibility accordingly.
  3. If ineligible, runs `UnregisterLocomotive(TrainCar)` to ensure standard rolling stock doesn't clutter the map.

---

### Patch 2: `TrainCar.OnDestroy` (Prefix)
* **Target Method**: `void OnDestroy()` on `TrainCar`
* **Trigger Point**: Fired when a train car is destroyed or unstreamed due to distance.
* **Logic Flow**:
  * Safely removes the train car instance from the `TrackedLocos` registry to prevent memory leaks and dangling references.

---

### Patch 3: `FastTravelDestination.RefreshMarkerVisibility` (Prefix)
* **Target Method**: `void RefreshMarkerVisibility()` on `FastTravelDestination`
* **Trigger Point**: Fired when the game map updates visibility parameters for teleport/caboose destinations.
* **Logic Flow**:
  * Intercepts visibility updates. If the associated game object contains a `TrainCar` component registered in the `TrackedLocos` registry, it dynamically sets `showOnMap = ShouldDrawLocomotive(trainCar)` based on active user settings.

---

### Live Setting Synchronization (`UpdateAllLocomotives`)
* Iterates through all registered locomotives in `TrackedLocos` and updates `showOnMap` and `RefreshMarkerVisibility()`.
* Invoked whenever settings are changed in `Main.OnGUI`, saved in `Main.OnSaveGUI`, or the mod is toggled in `Main.OnToggle`.

---

## 4. Development Setup & Build Specifications

### Target Environment
* **Platform**: Windows (.NET Framework 4.8 assembly)
* **Language Specification**: C# 7.3
* **Build Target**: x64 Dynamic Link Library (`DerailValleyMuseumMap.dll`)
* **Output Path**: `D:\steam\steamapps\common\Derail Valley\Mods\UnrestoredMuseumLocoTracker\`

### Dependency Assemblies (Required References)
To compile the project, the following library dependencies must be sourced from the local installation folder of *Derail Valley* (`DerailValley_Data\Managed\`) or the Unity Mod Manager installation directory:

| Assembly Name | Origin Path / Source | Description |
| :--- | :--- | :--- |
| `0Harmony.dll` | Unity Mod Manager installation folder | Used for C# runtime method hooking. |
| `UnityModManager.dll` | Unity Mod Manager installation folder | Mod injection interface & configurations. |
| `Assembly-CSharp.dll` | `DerailValley_Data\Managed\` | Core game classes (`TrainCar`, `Trainset`, `PlayerManager`). |
| `DV.ThingTypes.dll` | `DerailValley_Data\Managed\` | Object identifiers, livery descriptors, and cargo type enums. |
| `DV.BrakeSystem.dll` | `DerailValley_Data\Managed\` | Brake behaviors and air pressure metrics. |
| `UnityEngine.dll` | `DerailValley_Data\Managed\` | Monobehaviour structure and core Unity functions. |
| `UnityEngine.CoreModule.dll` | `DerailValley_Data\Managed\` | Unity transform and active game object utilities. |
| `UnityEngine.IMGUIModule.dll` | `DerailValley_Data\Managed\` | Immediate Mode GUI rendering (`GUILayout`, `GUI`). |
| `UnityEngine.PhysicsModule.dll` | `DerailValley_Data\Managed\` | Rigidbody systems and collision metrics. |
| `UnityEngine.UI.dll` | `DerailValley_Data\Managed\` | Standard Canvas UI interfaces. |
| `UnityEngine.UIModule.dll` | `DerailValley_Data\Managed\` | Basic layout and UI component descriptors. |
| `DV.Simulation.dll` | `DerailValley_Data\Managed\` | Resource container controller and simulation port values. |

### Build & Packaging Automation
An automated PowerShell script [package.ps1](file:///c:/Users/dmytr/source/repos/DerailValleyMuseumMap/package.ps1) is included in the root directory to clean, compile, stage, and bundle the mod for distribution.

* **Usage**:
  ```powershell
  powershell -ExecutionPolicy Bypass -File .\package.ps1
  ```
* **Output Package**: `dist/UnrestoredMuseumLocoTracker-v1.0.1.zip` containing:
  * `UnrestoredMuseumLocoTracker/info.json`
  * `UnrestoredMuseumLocoTracker/DerailValleyMuseumMap.dll`
