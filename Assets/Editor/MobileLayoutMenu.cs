using System.Linq;
using MightyHeroes.UI.Common;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MightyHeroes.EditorTools
{
    /// <summary>
    /// Applies the mobile layout values of the main menu and the battle HUD,
    /// so the HUD lines up on every phone. Both canvases scale by width
    /// (1350 and 1080 units wide on every device), so these values hold for
    /// all screen sizes; only the vertical space changes between phones.
    ///
    /// Main menu: works on the open MainMenuScene; one Undo reverts the run
    /// and the scene must be saved afterwards. Battle HUD: edits and saves
    /// the Battle UI Canvas prefab asset directly; revert it with git.
    /// Only active objects are changed.
    /// </summary>
    public static class MobileLayoutMenu
    {
        // CONSTANTS

        private const string MainMenuCanvasName = "Main Menu Canvas";
        private const string SafeAreaPath = "Safe Area Panel";
        private const string TopPanelPath = "Safe Area Panel/Top Panel";
        private const string CurrencyInfoPath = "Safe Area Panel/Top Panel/Currency Info";
        private const string ActionBarPath = "Safe Area Panel/Bottom Nav/Wrapper/ActionBar";

        /// <summary>Share of the iPhone top inset used; the rest is the hidden status bar.</summary>
        private const float TopInsetFactor = 0.75f;

        /// <summary>Top panel height; lower values move the avatar and currency up.</summary>
        private const float TopPanelHeight = 140f;

        /// <summary>Width of the icon (90) plus the value box (200) inside the gold and gem rows.</summary>
        private const float CurrencyRowWidth = 290f;

        private static readonly string[] CurrencyRowNames = { "Gold Info", "Gem Info" };

        /// <summary>Nav spacing that spreads five buttons over the 1310-unit safe width with no side padding.</summary>
        private const float ActionBarSpacing = 125f;

        private const string UndoName = "Apply Main Menu Layout";

        private const string BattleUiPrefabPath = "Assets/Prefabs/Gameplay/UI/Battle UI Canvas.prefab";
        private const string BattleSafeAreaPath = "Safe Area";
        private const string BattleTopPanelPath = "Safe Area/Top Panel";
        private const string BattleLeftPath = "Safe Area/Top Panel/Left";
        private const string BattleMiddlePath = "Safe Area/Top Panel/Middle";
        private const string BattleRightPath = "Safe Area/Top Panel/Right";
        private const string AvatarCirclePath = "Safe Area/Top Panel/Left/Avatar Circle";
        private const string TimerCirclePath = "Safe Area/Top Panel/Right/Timer Circle";
        private const string HeroBarsPath = "Safe Area/Top Panel/Middle/V2";
        private const string HeroHealthBarPath = "Safe Area/Top Panel/Middle/V2/Hero Health Bar View";

        /// <summary>Moves the battle top panel up; the avatar still clears the top edge on phones without a notch.</summary>
        private const float BattleTopPanelOffsetY = 16f;

        /// <summary>Moves the health, shield and ultimate bars right so they start just after the avatar circle.</summary>
        private const float HeroBarsOffsetX = 40f;

        /// <summary>Health bar width and x; its left edge stays aligned with the shield and ultimate bars.</summary>
        private const float HeroHealthBarWidth = 580f;
        private const float HeroHealthBarPositionX = -45f;

        /// <summary>Side margin of the battle HUD, the same as the main menu.</summary>
        private const int BattleSideMargin = 20;

        /// <summary>Width of the left and right columns: exactly the 220-unit avatar and timer circles.</summary>
        private const float BattleCornerWidth = 220f;

        // PUBLIC METHODS

        /// <summary>Applies the main menu mobile layout values to the open scene.</summary>
        [MenuItem("Mighty Heroes/UI/Apply Main Menu Layout")]
        public static void ApplyMainMenuLayout()
        {
            Transform canvas = FindActiveRoot(MainMenuCanvasName);

            if (canvas == null)
            {
                Debug.LogWarning($"Mighty Heroes: no active '{MainMenuCanvasName}' in the open scenes. Open MainMenuScene first.");
                return;
            }

            Undo.SetCurrentGroupName(UndoName);
            int undoGroup = Undo.GetCurrentGroup();

            ApplySafeArea(canvas, SafeAreaPath);
            ApplyTopPanel(canvas);
            ApplyCurrencyRows(canvas);
            ApplyActionBar(canvas);

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene);

            Debug.Log("Mighty Heroes: main menu layout applied. Check it in the Device Simulator, then save the scene.");
        }

        /// <summary>
        /// Applies the battle HUD layout to the Battle UI Canvas prefab: equal
        /// side margins, avatar and timer circles in fixed corner columns, and
        /// the hero bars starting after the avatar, and the HUD moved closer to
        /// the notch.
        /// </summary>
        [MenuItem("Mighty Heroes/UI/Apply Battle Layout")]
        public static void ApplyBattleLayout()
        {
            GameObject root = PrefabUtility.LoadPrefabContents(BattleUiPrefabPath);

            try
            {
                Transform canvas = root.transform;

                ApplySafeArea(canvas, BattleSafeAreaPath);
                ApplyBattleTopPanel(canvas);
                ApplyCornerColumn(canvas, BattleLeftPath);
                ApplyCornerColumn(canvas, BattleRightPath);
                ApplyMiddleColumn(canvas);
                CenterCircleHorizontally(canvas, AvatarCirclePath);
                CenterCircleHorizontally(canvas, TimerCirclePath);
                ApplyHeroBars(canvas);

                PrefabUtility.SaveAsPrefabAsset(root, BattleUiPrefabPath);
                Debug.Log("Mighty Heroes: battle layout applied and the Battle UI Canvas prefab saved. Check it in the Device Simulator.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        // PRIVATE METHODS

        /// <summary>Adds the SafeAreaFitter if missing and sets its top inset factor.</summary>
        private static void ApplySafeArea(Transform canvas, string safeAreaPath)
        {
            Transform safeArea = FindActive(canvas, safeAreaPath);

            if (safeArea == null)
                return;

            SafeAreaFitter fitter = safeArea.GetComponent<SafeAreaFitter>();

            if (fitter == null)
                fitter = Undo.AddComponent<SafeAreaFitter>(safeArea.gameObject);

            var serializedFitter = new SerializedObject(fitter);
            serializedFitter.FindProperty("_topInsetFactor").floatValue = TopInsetFactor;
            serializedFitter.ApplyModifiedProperties();
        }

        /// <summary>Lowers the top panel height so its centred content sits closer to the top.</summary>
        private static void ApplyTopPanel(Transform canvas)
        {
            if (FindActive(canvas, TopPanelPath) is not RectTransform topPanel)
                return;

            Undo.RecordObject(topPanel, UndoName);
            topPanel.sizeDelta = new Vector2(topPanel.sizeDelta.x, TopPanelHeight);
        }

        /// <summary>Sets the gold and gem rows to their real content width so they end at the right margin.</summary>
        private static void ApplyCurrencyRows(Transform canvas)
        {
            Transform currencyInfo = FindActive(canvas, CurrencyInfoPath);

            if (currencyInfo == null)
                return;

            foreach (Transform row in currencyInfo)
            {
                if (!row.gameObject.activeSelf || !CurrencyRowNames.Contains(row.name))
                    continue;

                LayoutElement layoutElement = row.GetComponent<LayoutElement>();

                if (layoutElement == null)
                    continue;

                Undo.RecordObject(layoutElement, UndoName);
                layoutElement.preferredWidth = CurrencyRowWidth;
            }
        }

        /// <summary>Removes the nav side padding and spreads the buttons evenly over the safe width.</summary>
        private static void ApplyActionBar(Transform canvas)
        {
            Transform actionBar = FindActive(canvas, ActionBarPath);
            HorizontalLayoutGroup layoutGroup = actionBar != null ? actionBar.GetComponent<HorizontalLayoutGroup>() : null;

            if (layoutGroup == null)
                return;

            Undo.RecordObject(layoutGroup, UndoName);
            layoutGroup.padding.left = 0;
            layoutGroup.padding.right = 0;
            layoutGroup.spacing = ActionBarSpacing;
            layoutGroup.childAlignment = TextAnchor.MiddleCenter;
        }

        /// <summary>
        /// Sets the battle top panel side padding, stops it from stretching its
        /// columns and moves it up slightly.
        /// </summary>
        private static void ApplyBattleTopPanel(Transform canvas)
        {
            Transform topPanel = FindActive(canvas, BattleTopPanelPath);
            HorizontalLayoutGroup layoutGroup = topPanel != null ? topPanel.GetComponent<HorizontalLayoutGroup>() : null;

            if (layoutGroup == null)
                return;

            if (topPanel is RectTransform topPanelRect)
                topPanelRect.anchoredPosition = new Vector2(topPanelRect.anchoredPosition.x, BattleTopPanelOffsetY);

            layoutGroup.padding.left = BattleSideMargin;
            layoutGroup.padding.right = BattleSideMargin;
            layoutGroup.childForceExpandWidth = false;
        }

        /// <summary>Gives a corner column the exact width of its circle and no flexible width.</summary>
        private static void ApplyCornerColumn(Transform canvas, string columnPath)
        {
            LayoutElement layoutElement = FindLayoutElement(canvas, columnPath);

            if (layoutElement == null)
                return;

            layoutElement.minWidth = BattleCornerWidth;
            layoutElement.preferredWidth = BattleCornerWidth;
            layoutElement.flexibleWidth = 0f;
        }

        /// <summary>Lets the middle column take the space left between the corner columns.</summary>
        private static void ApplyMiddleColumn(Transform canvas)
        {
            LayoutElement layoutElement = FindLayoutElement(canvas, BattleMiddlePath);

            if (layoutElement != null)
                layoutElement.flexibleWidth = 1f;
        }

        /// <summary>Centres a corner circle horizontally in its column, removing the old inward offset.</summary>
        private static void CenterCircleHorizontally(Transform canvas, string circlePath)
        {
            if (FindActive(canvas, circlePath) is RectTransform circle)
                circle.anchoredPosition = new Vector2(0f, circle.anchoredPosition.y);
        }

        /// <summary>
        /// Moves the hero bars right of the avatar and narrows the health bar so
        /// it ends before the timer circle.
        /// </summary>
        private static void ApplyHeroBars(Transform canvas)
        {
            if (FindActive(canvas, HeroBarsPath) is RectTransform heroBars)
                heroBars.anchoredPosition = new Vector2(HeroBarsOffsetX, heroBars.anchoredPosition.y);

            if (FindActive(canvas, HeroHealthBarPath) is RectTransform healthBar)
            {
                healthBar.anchoredPosition = new Vector2(HeroHealthBarPositionX, healthBar.anchoredPosition.y);
                healthBar.sizeDelta = new Vector2(HeroHealthBarWidth, healthBar.sizeDelta.y);
            }
        }

        /// <summary>Returns the LayoutElement of the active object at the path, or null.</summary>
        private static LayoutElement FindLayoutElement(Transform canvas, string path)
        {
            Transform target = FindActive(canvas, path);
            return target != null ? target.GetComponent<LayoutElement>() : null;
        }

        /// <summary>Returns the active root object with the given name in the loaded scenes.</summary>
        private static Transform FindActiveRoot(string rootName)
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                foreach (GameObject root in SceneManager.GetSceneAt(i).GetRootGameObjects())
                {
                    if (root.activeSelf && root.name == rootName)
                        return root.transform;
                }
            }

            return null;
        }

        /// <summary>Follows a slash-separated path, picking the active child at each step.</summary>
        private static Transform FindActive(Transform parent, string path)
        {
            Transform current = parent;

            foreach (string part in path.Split('/'))
            {
                current = current.Cast<Transform>().FirstOrDefault(child => child.gameObject.activeSelf && child.name == part);

                if (current == null)
                {
                    Debug.LogWarning($"Mighty Heroes: active '{part}' not found under '{parent.name}' (path '{path}').");
                    return null;
                }
            }

            return current;
        }
    }
}
