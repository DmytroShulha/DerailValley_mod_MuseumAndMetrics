using DV.ThingTypes;
using HarmonyLib;
using System;
using System.Reflection;
using UnityEngine; // Provides GUILayout
using UnityModManagerNet;

namespace DerailValleyMuseumMap
{
    public static class Main
    {
        public static UnityModManager.ModEntry Mod;
        public static Settings Settings;
        public static bool Enabled;
        private static GameObject hudObject;

        /// <summary>
        /// Entry point called by Unity Mod Manager upon game initialization.
        /// </summary>
        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            Mod = modEntry;
            Settings = UnityModManager.ModSettings.Load<Settings>(modEntry);
            Enabled = true;
            Mod.OnToggle = OnToggle;
            Mod.OnGUI = OnGUI;
            Mod.OnSaveGUI = OnSaveGUI;

            try
            {
                var harmony = new Harmony(modEntry.Info.Id);
                harmony.PatchAll(Assembly.GetExecutingAssembly());

                // Create a persistent GameObject to host the OnGUI HUD loop
                hudObject = new GameObject("DVMM_HUDOverlay");
                hudObject.AddComponent<HUDOverlay>();
                UnityEngine.Object.DontDestroyOnLoad(hudObject);

                Mod.Logger.Log("[DVMM] Mod initialized successfully.");
            }
            catch (Exception ex)
            {
                Mod.Logger.Error($"[DVMM] Failed to apply patches: {ex}");
                return false;
            }

            Mod.Logger.Log("[DerailValleyMuseumMap] Mod loaded and patches applied.");
            return true;
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool value)
        {
            Enabled = value;
            Mod.Logger.Log($"[DerailValleyMuseumMap] Mod Toggled: {(Enabled ? "Enabled" : "Disabled")}");
            MuseumLocoTrackerPatch.UpdateAllLocomotives();
            return true;
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            if (Settings == null) Settings = new Settings();

            bool museumSettingsChanged = false;

            // Section Museum
            GUILayout.BeginVertical("box");
            GUILayout.Label("<b>Museum Tracking</b>");
            bool newEnableMuseum = GUILayout.Toggle(
                Settings.enableMuseumMapTracker,
                " Show Museum Trains"
            );
            if (newEnableMuseum != Settings.enableMuseumMapTracker)
            {
                Settings.enableMuseumMapTracker = newEnableMuseum;
                museumSettingsChanged = true;
            }

            if (Settings.enableMuseumMapTracker)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Space(20);
                GUILayout.BeginVertical();

                bool newDE2 = GUILayout.Toggle(Settings.trackDE2, " DE2");
                if (newDE2 != Settings.trackDE2) { Settings.trackDE2 = newDE2; museumSettingsChanged = true; }

                bool newS282 = GUILayout.Toggle(Settings.trackS282, " S282");
                if (newS282 != Settings.trackS282) { Settings.trackS282 = newS282; museumSettingsChanged = true; }

                bool newS060 = GUILayout.Toggle(Settings.trackS060, " S060");
                if (newS060 != Settings.trackS060) { Settings.trackS060 = newS060; museumSettingsChanged = true; }

                bool newDM3 = GUILayout.Toggle(Settings.trackDM3, " DM3");
                if (newDM3 != Settings.trackDM3) { Settings.trackDM3 = newDM3; museumSettingsChanged = true; }

                bool newDH4 = GUILayout.Toggle(Settings.trackDH4, " DH4");
                if (newDH4 != Settings.trackDH4) { Settings.trackDH4 = newDH4; museumSettingsChanged = true; }

                bool newDE6 = GUILayout.Toggle(Settings.trackDE6, " DE6");
                if (newDE6 != Settings.trackDE6) { Settings.trackDE6 = newDE6; museumSettingsChanged = true; }

                GUILayout.EndVertical();
                GUILayout.EndHorizontal();
            }
            GUILayout.EndVertical();

            if (museumSettingsChanged)
            {
                MuseumLocoTrackerPatch.UpdateAllLocomotives();
            }

            GUILayout.Space(10);

            // Section Train Metrics
            GUILayout.BeginVertical("box");
            GUILayout.Label("<b>Train Metrics</b>");
            Settings.enableTrainStatsOverlay = GUILayout.Toggle(
                Settings.enableTrainStatsOverlay,
                " Enable On-Screen Train Metrics"
            );

            if (Settings.enableTrainStatsOverlay)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Space(20);
                GUILayout.BeginVertical();
                Settings.showCars = GUILayout.Toggle(Settings.showCars, " Cars");
                Settings.showLength = GUILayout.Toggle(Settings.showLength, " Length");
                Settings.showMass = GUILayout.Toggle(Settings.showMass, " Mass");
                Settings.showHandbrake = GUILayout.Toggle(Settings.showHandbrake, " Handbrake");
                Settings.showBrakedMass = GUILayout.Toggle(Settings.showBrakedMass, " Braked Mass");
                
                // Operational Metrics
                Settings.showBrakeLine = GUILayout.Toggle(Settings.showBrakeLine, " Brake Line Continuity");
                Settings.showRearPressure = GUILayout.Toggle(Settings.showRearPressure, " Rear-Car Pipe Pressure");
                Settings.showActiveLocos = GUILayout.Toggle(Settings.showActiveLocos, " Active Locos");
                Settings.showResourceAlerts = GUILayout.Toggle(Settings.showResourceAlerts, " Low Resource Alerts");

                // Cab Controls Toggles
                Settings.showThrottle = GUILayout.Toggle(Settings.showThrottle, " Show Throttle Level");
                Settings.showLocoBrake = GUILayout.Toggle(Settings.showLocoBrake, " Show Loco Brake Level");
                Settings.showTrainBrake = GUILayout.Toggle(Settings.showTrainBrake, " Show Train Brake Level");

                GUILayout.Space(10);
                GUILayout.Label("<b>HUD Position</b>");
                string[] positionNames = { "Top Left", "Top Right", "Bottom Left", "Bottom Right" };
                Settings.hudPosition = (HUDPosition)GUILayout.SelectionGrid(
                    (int)Settings.hudPosition,
                    positionNames,
                    2
                );
                GUILayout.EndVertical();
                GUILayout.EndHorizontal();
            }
            GUILayout.EndVertical();
        }

        private static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            Settings.Save(modEntry);
            MuseumLocoTrackerPatch.UpdateAllLocomotives();
        }
    }
}