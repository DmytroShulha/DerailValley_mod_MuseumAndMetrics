using UnityModManagerNet;

namespace DerailValleyMuseumMap
{
    public enum HUDPosition
    {
        TopLeft,
        TopRight,
        BottomLeft,
        BottomRight
    }

    public class Settings : UnityModManager.ModSettings
    {
        public bool enableMuseumMapTracker = true;
        
        // Loco specific tracking settings
        public bool trackDE2 = true;
        public bool trackS282 = false;
        public bool trackS060 = false;
        public bool trackDM3 = false;
        public bool trackDH4 = true;
        public bool trackDE6 = true;

        public bool enableTrainStatsOverlay = true;
        
        // Consist metrics settings
        public bool showCars = true;
        public bool showLength = true;
        public bool showMass = true;
        public bool showHandbrake = true;
        public bool showBrakedMass = true;

        // Operational metrics settings
        public bool showBrakeLine = true;
        public bool showRearPressure = true;
        public bool showActiveLocos = true;
        public bool showResourceAlerts = true;

        // Cab Control Settings
        public bool showThrottle = true;
        public bool showLocoBrake = true;
        public bool showTrainBrake = true;

        // HUD screen position
        public HUDPosition hudPosition = HUDPosition.TopRight;

        public override void Save(UnityModManager.ModEntry modEntry)
        {
            Save(this, modEntry);
        }
    }
}
