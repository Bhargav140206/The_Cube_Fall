using UnityEngine;

namespace Descent
{
    public enum Ability { EmergencyPlatform = 1, DeadStop = 2, GuideRamp = 3 }

    public enum AbilityTrigger { ButtonOnly = 0, DoubleTapOnly = 1, ButtonAndDoubleTap = 2 }

    /// <summary>Settings and high score that stay saved between games (was global.gd).</summary>
    public static class GameData
    {
        public static int HighScore;
        public static Ability SelectedAbility = Ability.EmergencyPlatform;
        public static float Volume = 1f;
        public static float TouchSensitivity = 1f;
        public static AbilityTrigger TriggerMode = AbilityTrigger.ButtonAndDoubleTap;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Init()
        {
            Load();
            ApplyVolume();
            // Phones default to 30 fps. The Godot game ran at 60.
            Application.targetFrameRate = 60;
        }

        public static void Load()
        {
            HighScore = PlayerPrefs.GetInt("high_score", 0);
            SelectedAbility = (Ability)Mathf.Clamp(PlayerPrefs.GetInt("selected_ability", 1), 1, 3);
            Volume = Mathf.Clamp01(PlayerPrefs.GetFloat("volume", 1f));
            TouchSensitivity = PlayerPrefs.GetFloat("touch_sensitivity", 1f);
            TriggerMode = (AbilityTrigger)Mathf.Clamp(PlayerPrefs.GetInt("trigger_mode", 2), 0, 2);
        }

        public static void Save()
        {
            PlayerPrefs.SetInt("high_score", HighScore);
            PlayerPrefs.SetInt("selected_ability", (int)SelectedAbility);
            PlayerPrefs.SetFloat("volume", Volume);
            PlayerPrefs.SetFloat("touch_sensitivity", TouchSensitivity);
            PlayerPrefs.SetInt("trigger_mode", (int)TriggerMode);
            PlayerPrefs.Save();
        }

        public static void ApplyVolume()
        {
            AudioListener.volume = Volume;
        }
    }
}
