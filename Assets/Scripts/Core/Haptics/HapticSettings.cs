using UnityEngine;

namespace MightyHeroes.Core.Haptics
{
    /// <summary>
    /// Player preference for haptic feedback, saved with PlayerPrefs.
    /// Haptics are on by default; a settings menu can toggle IsEnabled later.
    /// </summary>
    public static class HapticSettings
    {
        // CONSTANTS

        private const string EnabledKey = "MightyHeroes.Settings.HapticsEnabled";

        // PROPERTIES

        /// <summary>True when the player allows haptic feedback. Saved immediately when set.</summary>
        public static bool IsEnabled
        {
            get => PlayerPrefs.GetInt(EnabledKey, 1) == 1;
            set
            {
                PlayerPrefs.SetInt(EnabledKey, value ? 1 : 0);
                PlayerPrefs.Save();
            }
        }
    }
}
