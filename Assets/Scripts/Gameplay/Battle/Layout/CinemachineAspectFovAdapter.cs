using MightyHeroes.Core.Logging;
using Unity.Cinemachine;
using UnityEngine;

namespace MightyHeroes.Gameplay.Battle.Layout
{
    /// <summary>
    /// Keeps the horizontal field of view of a Cinemachine camera on screens
    /// narrower than the one the shot was framed for, so enemies at the sides
    /// stay in frame on tall phones. The vertical FOV only grows; on wider
    /// screens the framed FOV is used as is.
    ///
    /// Implemented as a Cinemachine extension: it widens the FOV of the camera
    /// state at the end of the pipeline and never writes the camera's Lens.
    /// The FOV set in the Lens therefore stays the framed value, also when
    /// Cinemachine's Save During Play copies play mode values back to the scene.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CinemachineAspectFovAdapter : CinemachineExtension
    {
        // CONSTANTS

        private const float MaxFieldOfView = 179f;
        private const float AspectTolerance = 0.0001f;

        // FIELDS

        [Tooltip("Width / height of the screen the shot was framed for (10:16 = 0.625).")]
        [SerializeField, Min(0.1f)] private float _referenceAspect = 0.625f;

        private float _lastLoggedAspect = -1f;

        // PROTECTED METHODS

        /// <summary>Widens the final vertical FOV so the horizontal FOV matches the reference aspect.</summary>
        /// <param name="vcam">Camera being processed.</param>
        /// <param name="stage">Pipeline stage that just ran.</param>
        /// <param name="state">Camera state to adjust.</param>
        /// <param name="deltaTime">Frame delta time.</param>
        protected override void PostPipelineStageCallback(CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
        {
            if (stage != CinemachineCore.Stage.Finalize || state.Lens.Orthographic)
                return;

            float aspect = GetAspect(state.Lens);

            if (aspect >= _referenceAspect)
                return;

            float framedFieldOfView = state.Lens.FieldOfView;
            float halfTangent = Mathf.Tan(framedFieldOfView * 0.5f * Mathf.Deg2Rad) * _referenceAspect / aspect;
            state.Lens.FieldOfView = Mathf.Min(2f * Mathf.Atan(halfTangent) * Mathf.Rad2Deg, MaxFieldOfView);

            LogAspectChange(aspect, framedFieldOfView, state.Lens.FieldOfView);
        }

        // PRIVATE METHODS

        /// <summary>Returns the output aspect from the lens, falling back to the screen.</summary>
        private static float GetAspect(LensSettings lens)
        {
            if (lens.Aspect > 0f)
                return lens.Aspect;

            return Screen.height > 0 ? (float)Screen.width / Screen.height : 1f;
        }

        /// <summary>Logs the widened FOV once per aspect change, not every frame.</summary>
        private void LogAspectChange(float aspect, float framedFieldOfView, float fieldOfView)
        {
            if (Mathf.Abs(aspect - _lastLoggedAspect) <= AspectTolerance)
                return;

            _lastLoggedAspect = aspect;
            GameLogger.Log(LogSourceType.BattleSystem, $"CinemachineAspectFovAdapter: '{name}' aspect {aspect:0.###}, FOV {framedFieldOfView:0.#} -> {fieldOfView:0.#}.");
        }
    }
}
