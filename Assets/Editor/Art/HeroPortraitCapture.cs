using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MightyHeroes.EditorTools.Art
{
    /// <summary>
    /// Renders the selected object through the main camera onto a transparent
    /// background at high resolution and saves it as a PNG, for the app icon
    /// and store art. Uses the scene lights; post processing is not applied.
    ///
    /// The selected object and its children are moved to a temporary layer for
    /// the render and restored afterwards; the scene is not modified.
    /// </summary>
    public static class HeroPortraitCapture
    {
        // CONSTANTS

        private const string MenuPath = "Mighty Heroes/Art/Capture Hero Portrait";
        private const string OutputPath = "Assets/Art/AppIcon/HeroPortrait_Capture.png";

        /// <summary>Layer used only during the render; expected to be unused by the project.</summary>
        private const int CaptureLayer = 31;

        /// <summary>Height of the rendered image in pixels; width follows the main camera aspect.</summary>
        private const int CaptureHeight = 4096;

        private const int DepthBits = 24;
        private const int AntiAliasing = 8;

        // PUBLIC METHODS

        /// <summary>Renders the selected object on a transparent background and saves the PNG.</summary>
        [MenuItem(MenuPath)]
        public static void CaptureSelected()
        {
            GameObject target = Selection.activeGameObject;
            Camera sourceCamera = Camera.main;

            if (target == null || sourceCamera == null)
            {
                Debug.LogWarning("Mighty Heroes: select the hero in the Hierarchy and make sure the scene has a camera tagged MainCamera.");
                return;
            }

            int width = Mathf.RoundToInt(CaptureHeight * sourceCamera.aspect);
            Dictionary<GameObject, int> originalLayers = MoveToCaptureLayer(target);
            var cameraObject = new GameObject("Hero Portrait Capture Camera") { hideFlags = HideFlags.HideAndDontSave };
            var renderTexture = new RenderTexture(width, CaptureHeight, DepthBits, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = AntiAliasing };

            try
            {
                Camera captureCamera = cameraObject.AddComponent<Camera>();
                captureCamera.CopyFrom(sourceCamera);
                captureCamera.cullingMask = 1 << CaptureLayer;
                captureCamera.clearFlags = CameraClearFlags.SolidColor;
                captureCamera.backgroundColor = Color.clear;
                captureCamera.allowHDR = false;
                captureCamera.targetTexture = renderTexture;
                captureCamera.Render();

                SavePng(renderTexture, width);
            }
            finally
            {
                RestoreLayers(originalLayers);
                Object.DestroyImmediate(cameraObject);
                renderTexture.Release();
                Object.DestroyImmediate(renderTexture);
            }
        }

        // PRIVATE METHODS

        /// <summary>Moves the object and its children to the capture layer and returns their original layers.</summary>
        private static Dictionary<GameObject, int> MoveToCaptureLayer(GameObject root)
        {
            var originalLayers = new Dictionary<GameObject, int>();

            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
            {
                originalLayers[child.gameObject] = child.gameObject.layer;
                child.gameObject.layer = CaptureLayer;
            }

            return originalLayers;
        }

        /// <summary>Puts every object back on its original layer.</summary>
        private static void RestoreLayers(Dictionary<GameObject, int> originalLayers)
        {
            foreach (KeyValuePair<GameObject, int> entry in originalLayers)
            {
                if (entry.Key != null)
                    entry.Key.layer = entry.Value;
            }
        }

        /// <summary>Reads the render texture and writes it as a PNG under Assets.</summary>
        private static void SavePng(RenderTexture renderTexture, int width)
        {
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = renderTexture;

            var texture = new Texture2D(width, CaptureHeight, TextureFormat.RGBA32, false);
            texture.ReadPixels(new Rect(0, 0, width, CaptureHeight), 0, 0);
            texture.Apply();

            RenderTexture.active = previous;

            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));
            File.WriteAllBytes(OutputPath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(OutputPath);
            Debug.Log($"Mighty Heroes: hero portrait saved to {OutputPath} ({width}x{CaptureHeight}).");
        }
    }
}
