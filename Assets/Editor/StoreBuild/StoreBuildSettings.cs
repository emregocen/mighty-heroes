using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace MightyHeroes.EditorTools.StoreBuild
{
    /// <summary>
    /// Applies the Player Settings needed for store builds (Google Play and
    /// App Store / TestFlight) from one menu command, so the setup is
    /// reviewable in code and can be re-applied after an editor upgrade.
    ///
    /// Version codes and build numbers are only raised to their first valid
    /// value; they are never lowered or reset. No keystore or signing
    /// passwords are stored here.
    ///
    /// Also sets the app icon (iOS and the default icon from one 1024 image,
    /// plus the Android adaptive icon from separate background and
    /// foreground layers) and sets up the splash screen: the Unity logo is off and the splash
    /// art (key art fading into the game logo) is shown on the studio navy
    /// background. The iOS launch screen shows the same art, so the native
    /// launch screen and the Unity splash look like one screen.
    /// </summary>
    public static class StoreBuildSettings
    {
        // CONSTANTS

        private const string MenuPath = "Mighty Heroes/Build/Apply Store Settings";

        private const string CompanyName = "GamaGumaGames";
        private const string ProductName = "Mighty Heroes";
        private const string Version = "0.1.0";
        private const string ApplicationIdentifier = "com.gamagumagames.mightyheroes";

        private const int AndroidTargetApiLevel = 36;
        private const AndroidSdkVersions AndroidMinApiLevel = AndroidSdkVersions.AndroidApiLevel26;

        private const string AppleTeamId = "6TTMZY38ST";
        private const string IosMinVersion = "15.0";
        private const string FirstIosBuildNumber = "1";

        private const string AppIconPath = "Assets/Art/AppIcon/AppIcon_1024.png";
        private const string AdaptiveIconBackgroundPath = "Assets/Art/AppIcon/AppIcon_Background.png";
        private const string AdaptiveIconForegroundPath = "Assets/Art/AppIcon/AppIcon_Foreground.png";
        private const string AdaptiveIconKindName = "Adaptive";
        private const int IconMaxTextureSize = 1024;

        private const string SplashTexturePath = "Assets/Art/Splash/Splash_Portrait.png";
        private const int SplashMaxTextureSize = 4096;

        /// <summary>Splash logo slot without a sprite: keeps the splash art on screen for this many seconds.</summary>
        private const float SplashDuration = 2.5f;

        /// <summary>Navy of the splash art; fills the screen edges on aspect ratios the art does not cover.</summary>
        private static readonly Color SplashBackgroundColor = new Color32(12, 16, 34, 255);

        // PUBLIC METHODS

        /// <summary>Applies the shared, Android and iOS store settings and saves the project.</summary>
        [MenuItem(MenuPath)]
        public static void ApplyStoreSettings()
        {
            ApplyCommonSettings();
            ApplyAndroidSettings();
            ApplyIosSettings();
            ApplyAppIcons();
            ApplySplashScreen();

            AssetDatabase.SaveAssets();

            Debug.Log($"Mighty Heroes: store settings applied. Id={ApplicationIdentifier}, version={Version}, " +
                      $"Android code={PlayerSettings.Android.bundleVersionCode}, iOS build={PlayerSettings.iOS.buildNumber}.");
        }

        // PRIVATE METHODS

        /// <summary>Company, product, version and a portrait-only screen orientation.</summary>
        private static void ApplyCommonSettings()
        {
            PlayerSettings.companyName = CompanyName;
            PlayerSettings.productName = ProductName;
            PlayerSettings.bundleVersion = Version;

            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToPortrait = true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
        }

        /// <summary>IL2CPP, ARM64, target API 36 and an App Bundle (AAB) build output.</summary>
        private static void ApplyAndroidSettings()
        {
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, ApplicationIdentifier);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);

            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidMinApiLevel;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)AndroidTargetApiLevel;

            if (PlayerSettings.Android.bundleVersionCode < 1)
                PlayerSettings.Android.bundleVersionCode = 1;

            EditorUserBuildSettings.buildAppBundle = true;
        }

        /// <summary>Bundle id, team, automatic signing, minimum iOS version and the first build number.</summary>
        private static void ApplyIosSettings()
        {
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, ApplicationIdentifier);

            PlayerSettings.iOS.appleDeveloperTeamID = AppleTeamId;
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;
            PlayerSettings.iOS.targetOSVersionString = IosMinVersion;

            if (string.IsNullOrEmpty(PlayerSettings.iOS.buildNumber) || PlayerSettings.iOS.buildNumber == "0")
                PlayerSettings.iOS.buildNumber = FirstIosBuildNumber;
        }

        /// <summary>
        /// Sets the 1024 icon as the default icon; iOS and Android generate
        /// every size from it. Then sets the Android adaptive icon layers.
        /// </summary>
        private static void ApplyAppIcons()
        {
            Texture2D appIcon = ImportIconTexture(AppIconPath);

            if (appIcon == null)
            {
                Debug.LogWarning($"Mighty Heroes: app icon not found at {AppIconPath}; icons not changed.");
                return;
            }

            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { appIcon }, IconKind.Any);
            ApplyAndroidAdaptiveIcon();
        }

        /// <summary>
        /// Sets the background and foreground layers of every Android adaptive
        /// icon size. Skipped when Android Build Support is not installed.
        /// </summary>
        private static void ApplyAndroidAdaptiveIcon()
        {
            Texture2D background = ImportIconTexture(AdaptiveIconBackgroundPath);
            Texture2D foreground = ImportIconTexture(AdaptiveIconForegroundPath);
            PlatformIconKind adaptiveKind = PlayerSettings.GetSupportedIconKinds(NamedBuildTarget.Android).FirstOrDefault(kind => kind.ToString().Contains(AdaptiveIconKindName));

            if (background == null || foreground == null || adaptiveKind == null)
            {
                Debug.LogWarning("Mighty Heroes: Android adaptive icon skipped (layers missing or Android Build Support not installed).");
                return;
            }

            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, adaptiveKind);

            foreach (PlatformIcon icon in icons)
                icon.SetTextures(background, foreground);

            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, adaptiveKind, icons);
        }

        /// <summary>Imports an icon image uncompressed without mipmaps and returns it.</summary>
        private static Texture2D ImportIconTexture(string path)
        {
            if (AssetImporter.GetAtPath(path) is not TextureImporter importer)
                return null;

            if (importer.mipmapEnabled || importer.textureCompression != TextureImporterCompression.Uncompressed || importer.maxTextureSize != IconMaxTextureSize)
            {
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = IconMaxTextureSize;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        /// <summary>
        /// Shows the splash art without the Unity logo, with a slow dolly zoom,
        /// and uses the same art for the iOS launch screen.
        /// </summary>
        private static void ApplySplashScreen()
        {
            Sprite splashSprite = ImportSplashSprite();

            if (splashSprite == null)
            {
                Debug.LogWarning($"Mighty Heroes: splash art not found at {SplashTexturePath}; splash screen not changed.");
                return;
            }

            PlayerSettings.SplashScreen.show = true;
            PlayerSettings.SplashScreen.showUnityLogo = false;
            PlayerSettings.SplashScreen.background = splashSprite;
            PlayerSettings.SplashScreen.backgroundPortrait = splashSprite;
            PlayerSettings.SplashScreen.backgroundColor = SplashBackgroundColor;
            PlayerSettings.SplashScreen.blurBackgroundImage = false;
            PlayerSettings.SplashScreen.overlayOpacity = 0f;
            PlayerSettings.SplashScreen.animationMode = PlayerSettings.SplashScreen.AnimationMode.Dolly;
            PlayerSettings.SplashScreen.logos = new[] { PlayerSettings.SplashScreenLogo.Create(SplashDuration, null) };

            PlayerSettings.iOS.SetiPhoneLaunchScreenType(iOSLaunchScreenType.ImageAndBackgroundRelative);
            PlayerSettings.iOS.SetLaunchScreenImage(splashSprite.texture, iOSLaunchScreenImageType.iPhonePortraitImage);
        }

        /// <summary>Imports the splash art as an uncompressed sprite and returns it.</summary>
        private static Sprite ImportSplashSprite()
        {
            if (AssetImporter.GetAtPath(SplashTexturePath) is not TextureImporter importer)
                return null;

            if (importer.textureType != TextureImporterType.Sprite || importer.maxTextureSize != SplashMaxTextureSize)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.maxTextureSize = SplashMaxTextureSize;
                importer.textureCompression = TextureImporterCompression.CompressedHQ;
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(SplashTexturePath);
        }
    }
}
