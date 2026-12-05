using System;
using MightyHeroes.Core.EventSystem;
using MightyHeroes.Core.Haptics;
using MightyHeroes.Gameplay.Combat.Payloads;
using MightyHeroes.Gameplay.Puzzle.Core;
using MightyHeroes.Gameplay.Puzzle.Payloads;
using MightyHeroes.Gameplay.Ultimate.Payloads;

namespace MightyHeroes.Gameplay.Battle.Haptics
{
    /// <summary>
    /// Plays haptic feedback for battle input and impacts:
    /// - a light tick each time a tile joins the selection chain;
    /// - an impact scaled by tile count when a match resolves;
    /// - a strong impact when the hero's ultimate starts;
    /// - when the hero is hit: light on combo steps, medium on the final step;
    /// - medium on the final hit of a hero combo of tier 3 or higher;
    /// - a burst of strong impacts when the kill camera starts; the killing
    ///   hit itself plays nothing, so the burst is not blended with a single
    ///   impact in the same frame.
    /// Created and disposed by BattleBootstrapper.
    /// </summary>
    public sealed class BattleHapticPresenter : IDisposable
    {
        // CONSTANTS

        /// <summary>Matches of this many tiles or more play a medium impact.</summary>
        private const int MediumMatchCount = 4;

        /// <summary>Matches of this many tiles or more play a heavy impact.</summary>
        private const int HeavyMatchCount = 6;

        /// <summary>Hero combos with this many steps or more are felt on their final hit.</summary>
        private const int StrongComboSteps = 3;

        // FIELDS

        private readonly EventHub _eventHub;
        private readonly IHapticService _hapticService;
        private readonly int _heroEntityId;

        private int _lastSelectionCount;
        private bool _isDisposed;

        // CONSTRUCTOR

        /// <summary>Creates the presenter and starts listening for puzzle and ultimate events.</summary>
        /// <param name="eventHub">Battle-scoped event hub.</param>
        /// <param name="hapticService">Service that plays the feedback.</param>
        /// <param name="heroEntityId">Entity id of the hero whose ultimate is felt.</param>
        public BattleHapticPresenter(EventHub eventHub, IHapticService hapticService, int heroEntityId)
        {
            _eventHub = eventHub;
            _hapticService = hapticService;
            _heroEntityId = heroEntityId;

            GameEvents.OnSelectionChanged.AddListener(OnSelectionChanged);
            _eventHub.PuzzleEvents.PuzzleTilesMatchedEvent.Register(OnPuzzleTilesMatched);
            _eventHub.HeroEvents.UltimateStartedEvent.Register(OnUltimateStarted);
            _eventHub.CombatEvents.CombatHitResolvedEvent.Register(OnCombatHitResolved);
            _eventHub.CombatEvents.KillCamRequestedEvent.Register(OnKillCamRequested);
        }

        // PUBLIC METHODS

        /// <summary>Stops listening for events.</summary>
        public void Dispose()
        {
            if (_isDisposed)
                return;

            GameEvents.OnSelectionChanged.RemoveListener(OnSelectionChanged);
            _eventHub.PuzzleEvents.PuzzleTilesMatchedEvent.Unregister(OnPuzzleTilesMatched);
            _eventHub.HeroEvents.UltimateStartedEvent.Unregister(OnUltimateStarted);
            _eventHub.CombatEvents.CombatHitResolvedEvent.Unregister(OnCombatHitResolved);
            _eventHub.CombatEvents.KillCamRequestedEvent.Unregister(OnKillCamRequested);
            _isDisposed = true;
        }

        // PRIVATE METHODS

        /// <summary>Returns the impact strength for a match of the given size.</summary>
        private static HapticType GetMatchHaptic(int matchCount)
        {
            if (matchCount >= HeavyMatchCount)
                return HapticType.Heavy;

            return matchCount >= MediumMatchCount ? HapticType.Medium : HapticType.Light;
        }

        // EVENT HANDLERS

        private void OnSelectionChanged(int selectionCount)
        {
            if (selectionCount > _lastSelectionCount)
                _hapticService.Play(HapticType.Selection);

            _lastSelectionCount = selectionCount;
        }

        private void OnPuzzleTilesMatched(PuzzleTilesMatchedPayload payload)
        {
            _hapticService.Play(GetMatchHaptic(payload.MatchCount));
        }

        private void OnUltimateStarted(UltimateStartedPayload payload)
        {
            if (payload.HeroEntityId == _heroEntityId)
                _hapticService.Play(HapticType.Heavy);
        }

        private void OnCombatHitResolved(CombatHitResolvedPayload payload)
        {
            bool isFinalStep = payload.StepIndex >= payload.TotalSteps;

            if (payload.TargetId == _heroEntityId)
            {
                _hapticService.Play(isFinalStep ? HapticType.Medium : HapticType.Light);
                return;
            }

            if (payload.AttackerId != _heroEntityId || !isFinalStep || payload.TotalSteps < StrongComboSteps)
                return;

            // A killing blow starts the kill camera, which plays the burst instead.
            if (payload.TargetWasAlive && !payload.TargetIsAliveAfter)
                return;

            _hapticService.Play(HapticType.Medium);
        }

        private void OnKillCamRequested(KillCamRequestedPayload payload)
        {
            _hapticService.Play(HapticType.HeavyBurst);
        }
    }
}
