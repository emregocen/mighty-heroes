namespace MightyHeroes.Core.Haptics
{
    /// <summary>
    /// Haptic service that plays nothing. Used in the editor and on platforms
    /// without haptic feedback.
    /// </summary>
    public sealed class NullHapticService : IHapticService
    {
        // PUBLIC METHODS

        /// <summary>Does nothing.</summary>
        /// <param name="type">Ignored.</param>
        public void Play(HapticType type)
        {
        }
    }
}
