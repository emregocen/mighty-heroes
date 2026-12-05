using MightyHeroes.Core.Logging;
using UnityEngine;

namespace MightyHeroes.Gameplay.Battle.Layout
{
    /// <summary>
    /// Keeps the puzzle board fully visible on screens narrower than the one
    /// it was laid out for. The orthographic size grows so the visible width
    /// never drops below the reference width; the bottom edge of the view
    /// stays at the same world height, so the board keeps its place at the
    /// bottom of the screen. The camera is then lowered by the bottom safe
    /// area, lifting the board above the home indicator.
    ///
    /// Runtime only: the camera's scene values are the reference and are
    /// never written back to the scene.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    [DisallowMultipleComponent]
    public sealed class PuzzleCameraFitter : MonoBehaviour
    {
        // CONSTANTS

        private const float MinAspect = 0.01f;

        // FIELDS

        [Tooltip("Width / height of the screen the board was laid out for (10:16 = 0.625).")]
        [SerializeField, Min(0.1f)] private float _referenceAspect = 0.625f;

        [Tooltip("Lift the board above the bottom safe area (home indicator).")]
        [SerializeField] private bool _fitBottomSafeArea = true;

        private Camera _camera;
        private float _baseOrthographicSize;
        private Vector3 _basePosition;
        private Rect _lastSafeArea;
        private Vector2Int _lastScreenSize;

        // UNITY CALLBACKS

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _baseOrthographicSize = _camera.orthographicSize;
            _basePosition = transform.position;

            ApplyFit();
        }

        private void Update()
        {
            if (Screen.safeArea != _lastSafeArea || Screen.width != _lastScreenSize.x || Screen.height != _lastScreenSize.y)
                ApplyFit();
        }

        // PRIVATE METHODS

        /// <summary>Sets the orthographic size and camera height for the current screen.</summary>
        private void ApplyFit()
        {
            _lastSafeArea = Screen.safeArea;
            _lastScreenSize = new Vector2Int(Screen.width, Screen.height);

            if (Screen.height <= 0)
                return;

            float aspect = Mathf.Max(_camera.aspect, MinAspect);
            float size = _baseOrthographicSize * Mathf.Max(1f, _referenceAspect / aspect);
            float bottomInset = _fitBottomSafeArea ? _lastSafeArea.yMin / Screen.height : 0f;

            // Keep the view's bottom edge where it was, then move it down by the inset.
            float positionY = _basePosition.y - _baseOrthographicSize + size - bottomInset * 2f * size;

            _camera.orthographicSize = size;
            transform.position = new Vector3(_basePosition.x, positionY, _basePosition.z);

            GameLogger.Log(LogSourceType.PuzzleSystem, $"PuzzleCameraFitter: aspect {aspect:0.###}, size {size:0.##}, bottom inset {bottomInset:0.###}.");
        }
    }
}
