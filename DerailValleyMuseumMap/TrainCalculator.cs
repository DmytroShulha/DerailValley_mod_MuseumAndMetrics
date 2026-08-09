using System;
using System.Collections.Generic;
using DV.ThingTypes;

namespace DerailValleyMuseumMap
{
    public struct ExtendedTrainStats
    {
        public int CarCount;
        public int AxleCount;
        public float TotalMassKg;
        public float TotalMassTons;
        public float TareMassTons;
        public float CargoMassTons;
        public float TotalLengthMeters;
        public int HandbrakesSetCount;
        public int TotalHandbrakesCount;
        public float BrakedMassTons;
        public float BrakedPercentage;
        public int HazmatCarCount;

        // Operational telemetry
        public bool IsBrakeLineComplete;
        public float RearBrakePipePressure;
        public int ActiveLocoCount;
        public List<string> LowResourceWarnings;

        // Cab Control Stats
        public bool HasActiveControls;
        public float ThrottleValue;
        public bool IsThrottleNotched;
        public float ThrottleNotchCount;
        public bool HasDynamicBrake;
        public float DynamicBrakeValue;
        public bool IsDynamicBrakeNotched;
        public float DynamicBrakeNotchCount;
        public float LocoBrakeValue;
        public float TrainBrakeValue;
    }

    public static class TrainCalculator
    {
        public static ExtendedTrainStats CalculateSetStats(Trainset trainset)
        {
            var stats = new ExtendedTrainStats();
            stats.LowResourceWarnings = new List<string>();
            stats.IsBrakeLineComplete = true;

            if (trainset == null || trainset.cars == null || trainset.cars.Count == 0)
                return stats;

            stats.CarCount = trainset.cars.Count;

            // 1. Check Brake Line Continuity using Brakeset reference uniformity
            object firstBrakeset = null;
            foreach (TrainCar car in trainset.cars)
            {
                if (car == null) continue;

                if (car.brakeSystem != null && car.brakeSystem.brakeset != null)
                {
                    if (firstBrakeset == null)
                    {
                        firstBrakeset = car.brakeSystem.brakeset;
                    }
                    else if (car.brakeSystem.brakeset != firstBrakeset)
                    {
                        stats.IsBrakeLineComplete = false;
                    }
                }
            }

            // 1b. Determine Reference Controlling Brakeset
            object referenceBrakeset = null;
            TrainCar playerCar = PlayerManager.Car;
            if (playerCar != null && trainset.cars.Contains(playerCar) && playerCar.brakeSystem != null && playerCar.brakeSystem.brakeset != null)
            {
                referenceBrakeset = playerCar.brakeSystem.brakeset;
            }
            else
            {
                foreach (TrainCar car in trainset.cars)
                {
                    if (car != null && car.IsLoco && car.brakeSystem != null && car.brakeSystem.brakeset != null)
                    {
                        referenceBrakeset = car.brakeSystem.brakeset;
                        break;
                    }
                }
                if (referenceBrakeset == null)
                {
                    referenceBrakeset = firstBrakeset;
                }
            }

            // 2. Determine Rear-Car Brake Pipe Pressure
            TrainCar tailCar = null;
            if (playerCar != null && trainset.cars.Count > 1)
            {
                int playerIndex = trainset.cars.IndexOf(playerCar);
                if (playerIndex >= 0)
                {
                    int distToStart = playerIndex;
                    int distToEnd = trainset.cars.Count - 1 - playerIndex;
                    tailCar = distToStart >= distToEnd ? trainset.cars[0] : trainset.cars[trainset.cars.Count - 1];
                }
            }
            if (tailCar == null)
            {
                tailCar = trainset.cars[trainset.cars.Count - 1];
            }

            if (tailCar != null && tailCar.brakeSystem != null)
            {
                stats.RearBrakePipePressure = tailCar.brakeSystem.brakePipePressure;
            }

            // 2b. Read Active Locomotive Cab Controls
            if (playerCar != null && playerCar.IsLoco && playerCar.SimController != null && playerCar.SimController.controlsOverrider != null)
            {
                var overrider = playerCar.SimController.controlsOverrider;
                stats.HasActiveControls = true;
                
                if (overrider.Throttle != null)
                {
                    stats.ThrottleValue = overrider.Throttle.Value;
                    stats.IsThrottleNotched = overrider.Throttle.IsNotched;
                    stats.ThrottleNotchCount = overrider.Throttle.NotchCount;
                }

                if (overrider.DynamicBrake != null)
                {
                    stats.HasDynamicBrake = true;
                    stats.DynamicBrakeValue = overrider.DynamicBrake.Value;
                    stats.IsDynamicBrakeNotched = overrider.DynamicBrake.IsNotched;
                    stats.DynamicBrakeNotchCount = overrider.DynamicBrake.NotchCount;
                }

                if (overrider.IndependentBrake != null)
                {
                    stats.LocoBrakeValue = overrider.IndependentBrake.Value;
                }

                if (overrider.Brake != null)
                {
                    stats.TrainBrakeValue = overrider.Brake.Value;
                }
            }

            // 3. Process each car for original stats + locomotive states
            foreach (TrainCar car in trainset.cars)
            {
                if (car == null) continue;

                // Axle Count
                stats.AxleCount += car.NumberOfAxles;

                // Mass Breakdown
                float totalCarMassKg = car.massController != null ? car.massController.TotalMass : 0f;
                float emptyCarMassKg = car.carLivery != null && car.carLivery.parentType != null ? car.carLivery.parentType.mass : totalCarMassKg;

                if (totalCarMassKg <= 0f) totalCarMassKg = emptyCarMassKg;

                float cargoMassKg = Math.Max(0f, totalCarMassKg - emptyCarMassKg);

                stats.TotalMassKg += totalCarMassKg;
                stats.TareMassTons += emptyCarMassKg / 1000f;
                stats.CargoMassTons += cargoMassKg / 1000f;

                // Length
                stats.TotalLengthMeters += car.InterCouplerDistance;

                // Handbrake Tracking
                if (car.brakeSystem != null && car.brakeSystem.hasHandbrake)
                {
                    stats.TotalHandbrakesCount++;
                    if (car.brakeSystem.handbrakePosition > 0.05f)
                    {
                        stats.HandbrakesSetCount++;
                    }
                }

                // Braked Mass: Car must belong to the controlling active brakeset and not be cut out
                if (referenceBrakeset != null &&
                    car.brakeSystem != null &&
                    car.brakeSystem.brakeset != null &&
                    car.brakeSystem.brakeset == referenceBrakeset &&
                    !car.brakeSystem.trainBrakeCutout)
                {
                    stats.BrakedMassTons += totalCarMassKg / 1000f;
                }

                // Hazmat Detection
                if (car.LoadedCargo != CargoType.None && IsHazmatCargo(car.LoadedCargo))
                {
                    stats.HazmatCarCount++;
                }

                // Locomotive Engine & Resource Checks
                if (car.IsLoco)
                {
                    bool isRunning = false;
                    if (car.SimController != null &&
                        car.SimController.controlsOverrider != null &&
                        car.SimController.controlsOverrider.EngineOnReader != null)
                    {
                        isRunning = car.SimController.controlsOverrider.EngineOnReader.IsOn;
                    }

                    if (isRunning)
                    {
                        stats.ActiveLocoCount++;

                        // Check Resource Levels
                        if (car.SimController.resourceContainerController != null &&
                            car.SimController.resourceContainerController.resourceContainers != null)
                        {
                            foreach (var container in car.SimController.resourceContainerController.resourceContainers)
                            {
                                if (container != null && container.capacity > 0f && container.amountReadOut != null)
                                {
                                    float currentVal = container.amountReadOut.Value;
                                    float ratio = currentVal / container.capacity;
                                    if (ratio < 0.15f)
                                    {
                                        string locoId = !string.IsNullOrEmpty(car.ID) ? car.ID : "Loco";
                                        stats.LowResourceWarnings.Add($"Low {container.resourceType} ({locoId})");
                                    }
                                }
                            }
                        }
                    }
                }
            }

            stats.TotalMassTons = stats.TotalMassKg / 1000f;
            if (stats.TotalMassTons > 0f)
            {
                stats.BrakedPercentage = (stats.BrakedMassTons / stats.TotalMassTons) * 100f;
            }

            return stats;
        }

        private static bool IsHazmatCargo(CargoType cargo)
        {
            string cargoName = cargo.ToString();
            return cargoName.IndexOf("Hazmat", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   cargoName.IndexOf("Oil", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   cargoName.IndexOf("Fuel", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   cargoName.IndexOf("Chemical", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   cargoName.IndexOf("Explosive", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   cargoName.IndexOf("Gas", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   cargoName.IndexOf("Acid", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
