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

        // PUBLIC METHODS

        /// <summary>Applies the shared, Android and iOS store settings and saves the project.</summary>
        [MenuItem(MenuPath)]
        public static void ApplyStoreSettings()
        {
            ApplyCommonSettings();
            ApplyAndroidSettings();
            ApplyIosSettings();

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
    }
}
