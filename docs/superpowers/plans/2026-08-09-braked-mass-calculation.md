# Braked Mass Calculation Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Correct the consist Braked Mass calculation in `TrainCalculator.cs` so all rolling stock (freight cars and locomotives) connected to the active brake line (`Brakeset`) count towards braked mass, and disconnected or cut-out cars are excluded.

**Architecture:** Identify the controlling `referenceBrakeset` for the consist (from `PlayerManager.Car`, active locomotive, or first initialized car), then evaluate each car in `trainset.cars` by checking `car.brakeSystem.brakeset == referenceBrakeset` and `!car.brakeSystem.trainBrakeCutout`.

**Tech Stack:** C# 7.3, .NET Framework 4.8, Derail Valley (`DV.BrakeSystem`, `Assembly-CSharp`).

## Global Constraints
- Target Framework: .NET Framework 4.8 / x64.
- Target Output: `D:\steam\steamapps\common\Derail Valley\Mods\UnrestoredMuseumLocoTracker\DerailValleyMuseumMap.dll`.

---

### Task 1: Update Braked Mass Calculation in TrainCalculator

**Files:**
- Modify: `DerailValleyMuseumMap/TrainCalculator.cs:50-160`

**Interfaces:**
- Consumes: `Trainset`, `TrainCar`, `TrainCar.brakeSystem`, `DV.Simulation.Brake.BrakeSystem.brakeset`, `DV.Simulation.Brake.BrakeSystem.trainBrakeCutout`
- Produces: `ExtendedTrainStats.BrakedMassTons`, `ExtendedTrainStats.BrakedPercentage`

- [ ] **Step 1: Implement Reference Brakeset Resolution and Car Braking Check in TrainCalculator.cs**

Update `TrainCalculator.cs` to resolve `referenceBrakeset` and replace `car.brakeSystem.hasTrainBrake` with continuity and cutout checks.

- [ ] **Step 2: Build the project using MSBuild**

Run: `powershell -Command "msbuild DerailValleyMuseumMap.sln /p:Configuration=Release /p:Platform=x64"`
Expected: Build succeeded with 0 errors.

- [ ] **Step 3: Commit changes**

Run:
```bash
git add DerailValleyMuseumMap/TrainCalculator.cs docs/superpowers/plans/2026-08-09-braked-mass-calculation.md
git commit -m "fix: calculate braked mass based on active brakeset continuity"
```
