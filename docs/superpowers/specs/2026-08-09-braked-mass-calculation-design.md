# Specification: Accurate Consist Braked Mass Calculation

**Date:** 2026-08-09  
**Status:** Approved  
**Target:** `DerailValleyMuseumMap` (Consist Metrics HUD)

---

## 1. Problem Statement
In Derail Valley, `TrainCar.brakeSystem.hasTrainBrake` indicates whether a vehicle contains a driver cab train brake controller valve (true only on locomotives). It does NOT indicate whether a freight car has air brake shoes and triple valve distributors.

Previously, `TrainCalculator.cs` checked `car.brakeSystem.hasTrainBrake`, resulting in:
- Freight cars and wagons never counted towards Braked Mass (0 tons).
- Locomotives always counted towards Braked Mass even when disconnected from the brake line (only coupled mechanically via chain).

## 2. Goals & Success Criteria
- All freight cars, wagons, and locomotives connected to the controlling locomotive's continuous brake pipe line (`Brakeset`) count towards `BrakedMassTons` and `BrakedPercentage`.
- Disconnected cars (separated by closed angle cocks or missing air hoses) do NOT count towards `BrakedMassTons`.
- Cars with isolated/cutout brake distributors (`trainBrakeCutout == true`) do NOT count towards `BrakedMassTons`.
- When all cars in the consist are fully connected and pressurized, `BrakedPercentage` displays 100%.

## 3. Technical Design

### 3.1 Reference Brakeset Resolution
To determine which cars are controlled by the driver's brake handle:
1. Check `PlayerManager.Car`. If it belongs to the consist and has `brakeSystem.brakeset != null`, assign it as `referenceBrakeset`.
2. If the player is not in a valid car, check the trainset for the first active/running locomotive with `brakeSystem.brakeset != null`.
3. Fallback to the first car in `trainset.cars` with `brakeSystem.brakeset != null`.

### 3.2 Car Filtering & Accumulation
For each car in `trainset.cars`:
- Add car mass to `TotalMassKg`.
- A car counts towards `BrakedMassTons` if and only if:
  1. `car.brakeSystem != null`
  2. `car.brakeSystem.brakeset != null` and `car.brakeSystem.brakeset == referenceBrakeset`
  3. `!car.brakeSystem.trainBrakeCutout`
- Compute `BrakedPercentage = (BrakedMassTons / TotalMassTons) * 100f` when `TotalMassTons > 0`.

## 4. Verification Plan
- Build assembly via MSBuild / PowerShell.
- Verify through code inspection and build artifact verification that `TrainCalculator.cs` properly handles all consist configurations.
