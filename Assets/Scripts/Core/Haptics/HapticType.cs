namespace MightyHeroes.Core.Haptics
{
    /// <summary>
    /// Kinds of haptic feedback the game plays, from the lightest to the strongest.
    /// Each platform maps them to its own native feedback.
    /// </summary>
    public enum HapticType
    {
        /// <summary>Very light tick, for a selection step such as adding a tile to the chain.</summary>
        Selection,

        /// <summary>Light impact.</summary>
        Light,

        /// <summary>Medium impact.</summary>
        Medium,

        /// <summary>Strong impact.</summary>
        Heavy,

        /// <summary>Short burst of strong impacts, for the biggest moments such as a kill camera.</summary>
        HeavyBurst
    }
}
