using System;
using UnityEngine;

namespace DerailValleyMuseumMap
{
    public class HUDOverlay : MonoBehaviour
    {
        private void OnGUI()
        {
            if (!Main.Enabled || Main.Settings == null || !Main.Settings.enableTrainStatsOverlay || !Application.isPlaying)
                return;

            var currentCar = PlayerManager.Car;
            if (currentCar == null || currentCar.trainset == null)
                return;

            var stats = TrainCalculator.CalculateSetStats(currentCar.trainset);

            // Calculate how many metrics we are rendering to compute dynamic HUD height
            int lineCount = 0;

            // Cab controls line counts (shown at the top)
            bool drawThrottle = Main.Settings.showThrottle && stats.HasActiveControls;
            bool drawLocoBrake = Main.Settings.showLocoBrake && stats.HasActiveControls;
            bool drawTrainBrake = Main.Settings.showTrainBrake && stats.HasActiveControls;

            if (drawThrottle) lineCount += 1;
            if (drawLocoBrake) lineCount += 1;
            if (drawTrainBrake) lineCount += 1;

            // Consist size / Length (collapsed to 1 line)
            if (Main.Settings.showCars || Main.Settings.showLength) lineCount += 1;

            // Weight breakdown (collapsed to 1 line)
            if (Main.Settings.showMass) lineCount += 1;

            // Brakes status group: Line + Rear BP Pressure + Handbrakes (collapsed to 1 line)
            if (Main.Settings.showBrakeLine || Main.Settings.showRearPressure || Main.Settings.showHandbrake) lineCount += 1;

            // Braked Mass Percentage (1 line)
            if (Main.Settings.showBrakedMass) lineCount += 1;

            // Resource Alerts (1 line per warning)
            if (Main.Settings.showResourceAlerts && stats.LowResourceWarnings != null)
            {
                lineCount += stats.LowResourceWarnings.Count;
            }

            // Hazmat Warning (1 line)
            if (stats.HazmatCarCount > 0) lineCount += 1;

            // Do not draw if no metrics are enabled or visible
            if (lineCount == 0) return;

            float width = 250f;
            float height = 30f + (lineCount * 22f);
            float margin = 20f;

            // Calculate screen coordinates based on position setting
            float x = 0f;
            float y = 0f;

            switch (Main.Settings.hudPosition)
            {
                case HUDPosition.TopLeft:
                    x = margin;
                    y = margin;
                    break;
                case HUDPosition.TopRight:
                    x = Screen.width - width - margin;
                    y = margin;
                    break;
                case HUDPosition.BottomLeft:
                    x = margin;
                    y = Screen.height - height - margin;
                    break;
                case HUDPosition.BottomRight:
                    x = Screen.width - width - margin;
                    y = Screen.height - height - margin;
                    break;
            }

            Rect hudRect = new Rect(x, y, width, height);

            // Draw Box with active locomotive count incorporated into title
            string titleText = "<b>Consist Metrics</b>";
            if (Main.Settings.showActiveLocos && stats.ActiveLocoCount > 0)
            {
                titleText = $"<b>Consist Metrics ({stats.ActiveLocoCount})</b>";
            }
            GUI.Box(hudRect, titleText);

            GUILayout.BeginArea(new Rect(hudRect.x + 10, hudRect.y + 22, width - 20, height - 25));

            // Draw Cab Controls if inside a locomotive (shown at the top)
            if (stats.HasActiveControls)
            {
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

                if (drawLocoBrake)
                {
                    DrawControlBar("Loco Brk", stats.LocoBrakeValue, new Color(1f, 0.9f, 0.1f));
                }

                if (drawTrainBrake)
                {
                    DrawControlBar("Train Brk", stats.TrainBrakeValue, new Color(1f, 0.2f, 0.2f));
                }
            }

            // Consist size & Length in 1 line
            if (Main.Settings.showCars || Main.Settings.showLength)
            {
                System.Collections.Generic.List<string> sizeParts = new System.Collections.Generic.List<string>();
                if (Main.Settings.showCars)
                {
                    sizeParts.Add($"Cars: <b>{stats.CarCount}</b>");
                }
                if (Main.Settings.showLength)
                {
                    sizeParts.Add($"Length: <b>{stats.TotalLengthMeters:F1} m</b>");
                }
                GUILayout.Label(string.Join("  |  ", sizeParts.ToArray()));
            }

            // Mass, Cargo, Tare in 1 line
            if (Main.Settings.showMass)
            {
                GUILayout.Label($"Mass: <b>{stats.TotalMassTons:F1} t</b> (C: {stats.CargoMassTons:F1} t / T: {stats.TareMassTons:F1} t)");
            }

            // Brakes: Line + Rear BP Pressure + Handbrake in 1 line
            if (Main.Settings.showBrakeLine || Main.Settings.showRearPressure || Main.Settings.showHandbrake)
            {
                System.Collections.Generic.List<string> brakeParts = new System.Collections.Generic.List<string>();
                if (Main.Settings.showBrakeLine)
                {
                    string pipeColor = stats.IsBrakeLineComplete ? "lime" : "red";
                    string pipeStatus = stats.IsBrakeLineComplete ? "OK" : "Split";
                    brakeParts.Add($"L: <color={pipeColor}><b>{pipeStatus}</b></color>");
                }
                if (Main.Settings.showRearPressure)
                {
                    brakeParts.Add($"Rbp: <b>{stats.RearBrakePipePressure:F2} bar</b>");
                }
                if (Main.Settings.showHandbrake)
                {
                    string handbrakeColor = stats.HandbrakesSetCount > 0 ? "orange" : "white";
                    brakeParts.Add($"HB: <color={handbrakeColor}><b>{stats.HandbrakesSetCount}/{stats.TotalHandbrakesCount}</b></color>");
                }
                GUILayout.Label("B: " + string.Join("  |  ", brakeParts.ToArray()));
            }

            if (Main.Settings.showBrakedMass)
            {
                GUILayout.Label($"Braked Mass: <b>{stats.BrakedPercentage:F0}%</b>");
            }

            // Low Resource Alerts
            if (Main.Settings.showResourceAlerts && stats.LowResourceWarnings != null)
            {
                foreach (var warning in stats.LowResourceWarnings)
                {
                    GUILayout.Label($"<color=orange><b>⚠️ {warning}</b></color>");
                }
            }

            // Hazmat Warning (Only shows if Hazmat cars are attached)
            if (stats.HazmatCarCount > 0)
            {
                GUILayout.Label($"Hazmat Cargo: <color=yellow><b>{stats.HazmatCarCount} Car{(stats.HazmatCarCount > 1 ? "s" : "")}</b></color>");
            }

            GUILayout.EndArea();
        }

        private void DrawControlBar(string label, float value, Color color, string valueText = null)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, GUILayout.Width(85f));

            // Compute layout position for graphical bar
            Rect barRect = GUILayoutUtility.GetRect(135f, 15f);

            // 1. Draw 1px hollow outline border (top, bottom, left, right)
            GUI.color = new Color(0.55f, 0.58f, 0.62f, 0.95f);
            GUI.DrawTexture(new Rect(barRect.x, barRect.y, barRect.width, 1f), Texture2D.whiteTexture); // Top
            GUI.DrawTexture(new Rect(barRect.x, barRect.y + barRect.height - 1f, barRect.width, 1f), Texture2D.whiteTexture); // Bottom
            GUI.DrawTexture(new Rect(barRect.x, barRect.y, 1f, barRect.height), Texture2D.whiteTexture); // Left
            GUI.DrawTexture(new Rect(barRect.x + barRect.width - 1f, barRect.y, 1f, barRect.height), Texture2D.whiteTexture); // Right

            // 2. Draw filled portion inside the border
            if (value > 0.005f)
            {
                GUI.color = color;
                float fillWidth = (barRect.width - 2f) * Mathf.Clamp01(value);
                GUI.DrawTexture(new Rect(barRect.x + 1f, barRect.y + 1f, fillWidth, barRect.height - 2f), Texture2D.whiteTexture);
            }

            GUI.color = Color.white;

            if (!string.IsNullOrEmpty(valueText))
            {
                GUILayout.Space(5);
                GUILayout.Label(valueText, GUILayout.Width(40f));
            }
            GUILayout.EndHorizontal();
        }
    }
}
