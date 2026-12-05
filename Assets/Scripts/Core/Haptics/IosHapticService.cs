#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace MightyHeroes.Core.Haptics
{
    /// <summary>
    /// Plays haptics with the iOS feedback generators through the native
    /// plugin in Assets/Plugins/iOS/HapticFeedback.mm: a selection tick for
    /// Selection, light, medium and heavy impacts, and a timed series of
    /// heavy impacts for HeavyBurst. The burst is timed natively, so it is
    /// not slowed by Time.timeScale.
    /// </summary>
    public sealed class IosHapticService : IHapticService
    {
        // CONSTANTS

        private const int LightImpactStyle = 0;
        private const int MediumImpactStyle = 1;
        private const int HeavyImpactStyle = 2;

        private const int BurstPulseCount = 3;
        private const double BurstPulseInterval = 0.07;

        // PUBLIC METHODS

        /// <summary>Plays the native feedback for the type when haptics are enabled.</summary>
        /// <param name="type">Feedback to play.</param>
        public void Play(HapticType type)
        {
            if (!HapticSettings.IsEnabled)
                return;

            switch (type)
            {
                case HapticType.Selection:
                    MightyHeroes_PlaySelectionHaptic();
                    break;
                case HapticType.Light:
                    MightyHeroes_PlayImpactHaptic(LightImpactStyle);
                    break;
                case HapticType.Medium:
                    MightyHeroes_PlayImpactHaptic(MediumImpactStyle);
                    break;
                case HapticType.Heavy:
                    MightyHeroes_PlayImpactHaptic(HeavyImpactStyle);
                    break;
                case HapticType.HeavyBurst:
                    MightyHeroes_PlayImpactBurst(HeavyImpactStyle, BurstPulseCount, BurstPulseInterval);
                    break;
            }
        }

        // PRIVATE METHODS

        [DllImport("__Internal")]
        private static extern void MightyHeroes_PlaySelectionHaptic();

        [DllImport("__Internal")]
        private static extern void MightyHeroes_PlayImpactHaptic(int style);

        [DllImport("__Internal")]
        private static extern void MightyHeroes_PlayImpactBurst(int style, int count, double interval);
    }
}
#endif
