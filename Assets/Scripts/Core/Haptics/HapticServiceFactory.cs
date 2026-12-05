namespace MightyHeroes.Core.Haptics
{
    /// <summary>
    /// Creates the haptic service for the current platform: native feedback on
    /// iOS and Android devices, a silent service in the editor and elsewhere.
    /// </summary>
    public static class HapticServiceFactory
    {
        // PUBLIC METHODS

        /// <summary>Returns a new haptic service for the running platform.</summary>
        public static IHapticService Create()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return new IosHapticService();
#elif UNITY_ANDROID && !UNITY_EDITOR
            return new AndroidHapticService();
#else
            return new NullHapticService();
#endif
        }
    }
}
