#if UNITY_ANDROID && !UNITY_EDITOR
using MightyHeroes.Core.Logging;
using UnityEngine;

namespace MightyHeroes.Core.Haptics
{
    /// <summary>
    /// Plays haptics through View.performHapticFeedback on the activity's
    /// root view. Needs no VIBRATE permission and follows the device's touch
    /// feedback setting, so it may be silent when the player turned it off.
    /// Calls are posted to the Android UI thread; HeavyBurst posts a series of
    /// long-press feedbacks with delays, so it is not slowed by Time.timeScale.
    /// </summary>
    public sealed class AndroidHapticService : IHapticService
    {
        // CONSTANTS

        // android.view.HapticFeedbackConstants
        private const int LongPress = 0;
        private const int VirtualKey = 1;
        private const int KeyboardTap = 3;
        private const int ClockTick = 4;

        private const int BurstPulseCount = 3;
        private const long BurstPulseIntervalMs = 70;

        // FIELDS

        private readonly AndroidJavaObject _activity;
        private readonly AndroidJavaObject _rootView;

        // CONSTRUCTOR

        /// <summary>Resolves the current activity and its root view once.</summary>
        public AndroidHapticService()
        {
            try
            {
                using var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                _activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

                using AndroidJavaObject window = _activity.Call<AndroidJavaObject>("getWindow");
                _rootView = window.Call<AndroidJavaObject>("getDecorView");
            }
            catch (AndroidJavaException exception)
            {
                GameLogger.Error(LogSourceType.System, $"AndroidHapticService: root view not available, haptics disabled. {exception.Message}");
            }
        }

        // PUBLIC METHODS

        /// <summary>Plays the feedback constant for the type when haptics are enabled.</summary>
        /// <param name="type">Feedback to play.</param>
        public void Play(HapticType type)
        {
            if (!HapticSettings.IsEnabled || _activity == null || _rootView == null)
                return;

            if (type == HapticType.HeavyBurst)
            {
                PlayBurst();
                return;
            }

            int feedbackConstant = GetFeedbackConstant(type);
            _activity.Call("runOnUiThread", new AndroidJavaRunnable(() => PerformFeedback(feedbackConstant)));
        }

        // PRIVATE METHODS

        /// <summary>Posts a series of long-press feedbacks on the root view's UI thread.</summary>
        private void PlayBurst()
        {
            for (int i = 0; i < BurstPulseCount; i++)
                _rootView.Call<bool>("postDelayed", new AndroidJavaRunnable(() => PerformFeedback(LongPress)), i * BurstPulseIntervalMs);
        }

        /// <summary>Performs one feedback on the root view. Must run on the UI thread.</summary>
        private void PerformFeedback(int feedbackConstant)
        {
            _rootView.Call<bool>("performHapticFeedback", feedbackConstant);
        }

        /// <summary>Maps a haptic type to the closest Android feedback constant.</summary>
        private static int GetFeedbackConstant(HapticType type)
        {
            switch (type)
            {
                case HapticType.Selection:
                    return ClockTick;
                case HapticType.Light:
                    return KeyboardTap;
                case HapticType.Medium:
                    return VirtualKey;
                default:
                    return LongPress;
            }
        }
    }
}
#endif
