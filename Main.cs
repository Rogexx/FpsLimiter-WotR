using UnityEngine;
using UnityModManagerNet;

namespace FpsLimiter
{
    public class Settings : UnityModManager.ModSettings
    {
        public int TargetFps = 72;
        public override void Save(UnityModManager.ModEntry e) { Save(this, e); }
    }

    public static class Main
    {
        static Settings S;
        static float timer;

        public static bool Load(UnityModManager.ModEntry entry)
        {
            S = UnityModManager.ModSettings.Load<Settings>(entry);
            entry.OnGUI = e =>
            {
                GUILayout.Label("FPS limit: " + S.TargetFps);
                S.TargetFps = (int)GUILayout.HorizontalSlider(S.TargetFps, 30, 240, GUILayout.Width(300));
            };
            entry.OnSaveGUI = e => S.Save(e);
            entry.OnUpdate = (e, dt) =>
            {
                // el juego puede resetear esto al cambiar opciones o escenas, así que lo reaplico
                timer += Time.unscaledDeltaTime;
                if (timer < 1f) return;
                timer = 0f;
                Apply();
            };
            Apply();
            return true;
        }

        static void Apply()
        {
            if (QualitySettings.vSyncCount != 0) QualitySettings.vSyncCount = 0;
            if (Application.targetFrameRate != S.TargetFps) Application.targetFrameRate = S.TargetFps;
        }
    }
}