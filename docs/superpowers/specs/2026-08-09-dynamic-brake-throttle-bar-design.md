# Specification: Dynamic Brake and Throttle Bar Integration

**Date:** 2026-08-09  
**Status:** Approved  
**Target:** `DerailValleyMuseumMap` (Consist Metrics HUD)

---

## 1. Overview & Problem Statement
Locomotives with dynamic braking (such as DE6 and DH4) apply regenerative/electrical braking through dynamic brake controls. Currently, the Consist Metrics HUD only displays Throttle, Independent Brake, and Train Brake. 

Instead of adding another line to the HUD, the Throttle progress bar line will be repurposed dynamically:
- When dynamic braking is applied (`DynamicBrakeValue > 0.01f`), the bar switches to dynamic braking mode with a blue bar and `DynB` label.
- When dynamic brake is not applied (idle or throttling), the bar displays the throttle with a green bar and `Trot` label.

## 2. Requirements & Behavior Matrix

| Condition | Label Display | Bar Color | Fill Value |
| :--- | :--- | :--- | :--- |
| **Dynamic Brake Applied** (`DynamicBrakeValue > 0.01f`) | `DynB X/Y` (notched) or `DynB X%` (continuous) | Blue (`Color(0.15f, 0.55f, 1.0f)`) | `DynamicBrakeValue` |
| **Throttle Applied or Idle** (`DynamicBrakeValue <= 0.01f`) | `Trot X/Y` (notched) or `Trot X%` (continuous) | Green (`Color(0.2f, 0.8f, 0.2f)`) | `ThrottleValue` |

## 3. Technical Changes

### 3.1 ExtendedTrainStats in `TrainCalculator.cs`
Add the following fields:
```csharp
public bool HasDynamicBrake;
public float DynamicBrakeValue;
public bool IsDynamicBrakeNotched;
public float DynamicBrakeNotchCount;
```

### 3.2 Reading Controls in `TrainCalculator.cs`
Inside `TrainCalculator.CalculateSetStats`:
```csharp
if (overrider.DynamicBrake != null)
{
    stats.HasDynamicBrake = true;
    stats.DynamicBrakeValue = overrider.DynamicBrake.Value;
    stats.IsDynamicBrakeNotched = overrider.DynamicBrake.IsNotched;
    stats.DynamicBrakeNotchCount = overrider.DynamicBrake.NotchCount;
}
```

### 3.3 HUD Rendering in `HUDOverlay.cs`
When `drawThrottle` is true:
- Check `bool isDynamicBraking = stats.HasDynamicBrake && stats.DynamicBrakeValue > 0.01f;`
- Dynamically format label and choose color (Blue vs Green) and value (`DynamicBrakeValue` vs `ThrottleValue`).
- Call `DrawControlBar(...)`.

## 4. Verification Plan
- Compile project with `package.ps1` (`dotnet build -c Release`).
- Verify in-game on locomotives with dynamic brakes (DE6 / DH4) and without dynamic brakes (DE2 / S282 / DM3).
