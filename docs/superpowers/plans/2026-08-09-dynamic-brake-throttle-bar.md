# Dynamic Brake and Throttle Bar Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Rework the cab throttle progress bar so it dynamically reuses its space to show dynamic braking in blue when applied, and defaults to green throttle when idle or accelerating.

**Architecture:** Extend `ExtendedTrainStats` with dynamic brake fields, populate them in `TrainCalculator.cs` from `overrider.DynamicBrake`, and update `HUDOverlay.cs` to render blue `DynB` when dynamic braking is active and green `Trot` otherwise.

**Tech Stack:** C# 7.3, .NET Framework 4.8, Unity IMGUI, Derail Valley (`Assembly-CSharp`).

## Global Constraints
- Target Framework: .NET Framework 4.8 / x64.
- Target Output: `D:\steam\steamapps\common\Derail Valley\Mods\UnrestoredMuseumLocoTracker\DerailValleyMuseumMap.dll`.

---

### Task 1: Add Dynamic Brake Support to TrainCalculator and HUDOverlay

**Files:**
- Modify: `DerailValleyMuseumMap/TrainCalculator.cs:25-35, 125-145`
- Modify: `DerailValleyMuseumMap/HUDOverlay.cs:95-115`
- Modify: `Agent.md:110-125`

**Interfaces:**
- Consumes: `overrider.DynamicBrake.Value`, `overrider.DynamicBrake.IsNotched`, `overrider.DynamicBrake.NotchCount`
- Produces: `stats.HasDynamicBrake`, `stats.DynamicBrakeValue`, `stats.IsDynamicBrakeNotched`, `stats.DynamicBrakeNotchCount`

- [ ] **Step 1: Update ExtendedTrainStats and TrainCalculator.cs**

Add fields to `ExtendedTrainStats`:
```csharp
public bool HasDynamicBrake;
public float DynamicBrakeValue;
public bool IsDynamicBrakeNotched;
public float DynamicBrakeNotchCount;
```

Populate them in `TrainCalculator.CalculateSetStats`:
```csharp
if (overrider.DynamicBrake != null)
{
    stats.HasDynamicBrake = true;
    stats.DynamicBrakeValue = overrider.DynamicBrake.Value;
    stats.IsDynamicBrakeNotched = overrider.DynamicBrake.IsNotched;
    stats.DynamicBrakeNotchCount = overrider.DynamicBrake.NotchCount;
}
```

- [ ] **Step 2: Update HUDOverlay.cs to dynamically switch bar appearance**

In `HUDOverlay.cs`:
```csharp
if (drawThrottle)
{
    bool isDynamicBraking = stats.HasDynamicBrake && stats.DynamicBrakeValue > 0.01f;
    string controlLabel;
    Color barColor;
    float barValue;

    if (isDynamicBraking)
    {
        controlLabel = stats.IsDynamicBrakeNotched && stats.DynamicBrakeNotchCount > 0
            ? $"DynB {(int)Math.Round(stats.DynamicBrakeValue * stats.DynamicBrakeNotchCount)}/{stats.DynamicBrakeNotchCount}"
            : $"DynB {stats.DynamicBrakeValue * 100f:F0}%";
        barColor = new Color(0.15f, 0.55f, 1.0f);
        barValue = stats.DynamicBrakeValue;
    }
    else
    {
        controlLabel = stats.IsThrottleNotched && stats.ThrottleNotchCount > 0
            ? $"Trot {(int)Math.Round(stats.ThrottleValue * stats.ThrottleNotchCount)}/{stats.ThrottleNotchCount}"
            : $"Trot {stats.ThrottleValue * 100f:F0}%";
        barColor = new Color(0.2f, 0.8f, 0.2f);
        barValue = stats.ThrottleValue;
    }

    DrawControlBar(controlLabel, barValue, barColor);
}
```

- [ ] **Step 3: Update documentation in Agent.md**

Reflect the new fields in `ExtendedTrainStats` and UI rendering details in `Agent.md`.

- [ ] **Step 4: Build and package using package.ps1**

Run: `powershell -ExecutionPolicy Bypass -File .\package.ps1`
Expected: Build succeeded with 0 errors, zip created and DLL staged.

- [ ] **Step 5: Commit changes**

Run:
```bash
git add DerailValleyMuseumMap/TrainCalculator.cs DerailValleyMuseumMap/HUDOverlay.cs Agent.md docs/superpowers/plans/2026-08-09-dynamic-brake-throttle-bar.md
git commit -m "feat: integrate dynamic brake into throttle HUD bar"
```
