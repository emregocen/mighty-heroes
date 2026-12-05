using MightyHeroes.Core.Logging;
using UnityEngine;

namespace MightyHeroes.UI.Common
{
    /// <summary>
    /// Fits the attached RectTransform's anchors to the device safe area, so
    /// its children stay clear of the notch, the Dynamic Island, rounded
    /// corners and the home indicator. Existing offsets are kept, so a
    /// container can still add its own margin inside the safe area.
    ///
    /// Put it on a full-screen container under the canvas and place the HUD
    /// inside that container. Re-applies when the screen or safe area changes.
    ///
    /// The top safe area on iPhones also covers the status bar, which is
    /// hidden in game, so the full inset leaves a visible gap under the notch.
    /// Top Inset Factor applies only part of it; check notch and Dynamic
    /// Island devices in the Device Simulator when lowering it.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        // FIELDS

        [Header("Edges")]
        [Tooltip("Keep children below the notch / Dynamic Island.")]
        [SerializeField] private bool _fitTop = true;

        [Tooltip("Keep children above the home indicator.")]
        [SerializeField] private bool _fitBottom = true;

        [Tooltip("Keep children clear of the left edge (landscape notch).")]
        [SerializeField] private bool _fitLeft = true;

        [Tooltip("Keep children clear of the right edge (landscape notch).")]
        [SerializeField] private bool _fitRight = true;

        [Tooltip("Share of the top inset to apply. 1 = full safe area; lower values move the HUD closer to the notch.")]
        [SerializeField, Range(0f, 1f)] private float _topInsetFactor = 1f;

        private RectTransform _rectTransform;
        private Rect _lastSafeArea;
        private Vector2Int _lastScreenSize;

        // UNITY CALLBACKS

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            ApplySafeArea();
        }

        private void Update()
        {
            if (Screen.safeArea != _lastSafeArea || Screen.width != _lastScreenSize.x || Screen.height != _lastScreenSize.y)
                ApplySafeArea();
        }

        // PRIVATE METHODS

        /// <summary>Converts the safe area to normalized anchors and applies the enabled edges.</summary>
        private void ApplySafeArea()
        {
            _lastSafeArea = Screen.safeArea;
            _lastScreenSize = new Vector2Int(Screen.width, Screen.height);

            if (Screen.width <= 0 || Screen.height <= 0)
                return;

            Vector2 screenSize = new Vector2(Screen.width, Screen.height);
            Vector2 anchorMin = _lastSafeArea.position / screenSize;
            Vector2 anchorMax = (_lastSafeArea.position + _lastSafeArea.size) / screenSize;

            if (!_fitLeft)
                anchorMin.x = 0f;

            if (!_fitBottom)
                anchorMin.y = 0f;

            if (!_fitRight)
                anchorMax.x = 1f;

            anchorMax.y = _fitTop ? 1f - (1f - anchorMax.y) * _topInsetFactor : 1f;

            _rectTransform.anchorMin = anchorMin;
            _rectTransform.anchorMax = anchorMax;

            GameLogger.Log(LogSourceType.UI, $"SafeAreaFitter: '{name}' fitted to {_lastSafeArea} on {_lastScreenSize.x}x{_lastScreenSize.y}.");
        }
    }
}
