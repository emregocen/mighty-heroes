#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace MightyHeroes.EditorTools.StoreBuild
{
    /// <summary>
    /// After an iOS build, declares in the Xcode project's Info.plist that the
    /// game uses no non-exempt encryption, so App Store Connect does not ask
    /// the export compliance question for every uploaded build.
    /// Compiled only while iOS is the active build target.
    /// </summary>
    public sealed class IosInfoPlistPostprocessor : IPostprocessBuildWithReport
    {
        // CONSTANTS

        private const string InfoPlistFileName = "Info.plist";
        private const string EncryptionKey = "ITSAppUsesNonExemptEncryption";

        // PROPERTIES

        /// <summary>Runs with the default order; no other postprocessor depends on it.</summary>
        public int callbackOrder => 0;

        // PUBLIC METHODS

        /// <summary>Sets ITSAppUsesNonExemptEncryption to false in the generated Info.plist.</summary>
        /// <param name="report">Report of the finished build.</param>
        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.iOS)
                return;

            string plistPath = Path.Combine(report.summary.outputPath, InfoPlistFileName);

            if (!File.Exists(plistPath))
            {
                Debug.LogWarning($"Mighty Heroes: Info.plist not found at '{plistPath}'; encryption key not set.");
                return;
            }

            var plist = new PlistDocument();
            plist.ReadFromFile(plistPath);
            plist.root.SetBoolean(EncryptionKey, false);
            plist.WriteToFile(plistPath);

            Debug.Log($"Mighty Heroes: {EncryptionKey}=false written to Info.plist.");
        }
    }
}
#endif
