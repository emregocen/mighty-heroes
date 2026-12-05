namespace MightyHeroes.Core.Haptics
{
    /// <summary>
    /// Plays short haptic feedback on the device. Implementations do nothing
    /// on platforms without haptics and when the player turned haptics off.
    /// </summary>
    public interface IHapticService
    {
        /// <summary>Plays the given feedback if haptics are enabled and supported.</summary>
        /// <param name="type">Feedback to play.</param>
        void Play(HapticType type);
    }
}
