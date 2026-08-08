using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using DV.ThingTypes;
using DV.Teleporters;

namespace DerailValleyMuseumMap
{
    public static class MuseumLocoTrackerPatch
    {
        // Central HashSet registry to remember tracked locomotives
        private static readonly HashSet<TrainCar> TrackedLocos = new HashSet<TrainCar>();

        // 1. Hook into TrainCar.Start on spawn
        [HarmonyPatch(typeof(TrainCar), "Start")]
        public static class TrainCar_Start_Patch
        {
            [HarmonyPostfix]
            public static void Postfix(TrainCar __instance)
            {
                if (!Main.Enabled || __instance == null) return;

                try
                {
                    if (ShouldTrackLocomotive(__instance))
                    {
                        RegisterAndExpose(__instance);
                    }
                    else
                    {
                        UnregisterAndHide(__instance);
                    }
                }
                catch (Exception ex)
                {
                    Main.Mod.Logger.Error($"[DVMM-Error] Start_Postfix failed for {__instance?.ID}: {ex}");
                }
            }
        }

        // 2. Hook into TrainCar.OnDestroy for memory cleanup when cars unstream
        [HarmonyPatch(typeof(TrainCar), "OnDestroy")]
        public static class TrainCar_OnDestroy_Patch
        {
            [HarmonyPrefix]
            public static void Prefix(TrainCar __instance)
            {
                if (__instance != null && TrackedLocos.Contains(__instance))
                {
                    TrackedLocos.Remove(__instance);
                }
            }
        }

        // 3. Force visibility on every map refresh event using the HashSet
        [HarmonyPatch(typeof(FastTravelDestination), "RefreshMarkerVisibility")]
        public static class FastTravelDestination_Refresh_Patch
        {
            [HarmonyPrefix]
            public static void Prefix(FastTravelDestination __instance)
            {
                if (!Main.Enabled || __instance == null) return;

                var trainCar = __instance.GetComponent<TrainCar>();
                if (trainCar != null)
                {
                    if (TrackedLocos.Contains(trainCar))
                    {
                        // Ensure it is never hidden by game updates
                        __instance.showOnMap = true;
                    }
                }
            }
        }

        /// <summary>
        /// Filters locomotives based on user criteria (Excludes PlayerSpawned == false and non-loco slugs/tenders).
        /// </summary>
        private static bool ShouldTrackLocomotive(TrainCar car)
        {
            if (car == null) return false;

            // Check if museum tracking is enabled globally in settings
            if (Main.Settings == null || !Main.Settings.enableMuseumMapTracker)
                return false;

            // 1. Must be a powered locomotive type (exclude DE6 Slugs and Tenders)
            bool isLoco = car.IsLoco || IsLocomotiveEnum(car.carType);
            if (!isLoco || car.carType == TrainCarType.Tender || car.carType == TrainCarType.LocoDE6Slug)
                return false;

            // 2. Exclude cars where playerSpawnedCar is false
            if (!car.playerSpawnedCar)
                return false;

            // 3. Evaluate individual locomotive filters
            switch (car.carType)
            {
                case TrainCarType.LocoShunter:
                    return Main.Settings.trackDE2;
                case TrainCarType.LocoSteamHeavy:
                    return Main.Settings.trackS282;
                case TrainCarType.LocoS060:
                    return Main.Settings.trackS060;
                case TrainCarType.LocoDM3:
                    return Main.Settings.trackDM3;
                case TrainCarType.LocoDH4:
                    return Main.Settings.trackDH4;
                case TrainCarType.LocoDiesel:
                    return Main.Settings.trackDE6;
                default:
                    // Track any other custom/unmapped locos by default (e.g. BE2, DM1U, Railbus)
                    return true;
            }
        }

        private static bool IsLocomotiveEnum(TrainCarType carType)
        {
            switch (carType)
            {
                case TrainCarType.LocoShunter:      // DE2
                case TrainCarType.LocoSteamHeavy:   // S282
                case TrainCarType.LocoS060:         // S060
                case TrainCarType.LocoRailbus:
                case TrainCarType.LocoDM1U:
                case TrainCarType.LocoDiesel:       // DE6
                case TrainCarType.LocoDH4:          // DH4
                case TrainCarType.LocoDM3:          // DM3
                case TrainCarType.LocoMicroshunter: // BE2
                    return true;
                default:
                    return false;
            }
        }

        private static void RegisterAndExpose(TrainCar car)
        {
            if (!TrackedLocos.Contains(car))
            {
                TrackedLocos.Add(car);
            }

            var ftDest = car.GetComponent<DynamicFastTravelDestination>();
            if (ftDest == null)
            {
                ftDest = car.gameObject.AddComponent<DynamicFastTravelDestination>();
            }

            if (ftDest != null)
            {
                ftDest.markerType = FastTravelDestination.MarkerType.Caboose;

                string modelName = GetModelName(car.carType);
                string carId = !string.IsNullOrEmpty(car.ID) ? car.ID : car.carLivery?.id ?? "Loco";

                ftDest.SetMarkerName($"[Museum] {modelName} ({carId})");
                ftDest.showOnMap = true;
                ftDest.RefreshMarkerVisibility();
            }
        }

        private static void UnregisterAndHide(TrainCar car)
        {
            if (TrackedLocos.Contains(car))
            {
                TrackedLocos.Remove(car);
            }

            var ftDest = car.GetComponent<DynamicFastTravelDestination>();
            if (ftDest != null)
            {
                ftDest.showOnMap = false;
                ftDest.RefreshMarkerVisibility();
            }
        }

        private static string GetModelName(TrainCarType carType)
        {
            switch (carType)
            {
                case TrainCarType.LocoShunter: return "DE2";
                case TrainCarType.LocoSteamHeavy: return "S282";
                case TrainCarType.LocoS060: return "S060";
                case TrainCarType.LocoDM3: return "DM3";
                case TrainCarType.LocoDH4: return "DH4";
                case TrainCarType.LocoDiesel: return "DE6";
                case TrainCarType.LocoMicroshunter: return "BE2";
                case TrainCarType.LocoRailbus: return "Railbus";
                default: return carType.ToString();
            }
        }
    }
}