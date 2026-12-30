#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace TapMind.CustomAdapter.Editor
{
    /// <summary>
    /// Adds -ObjC to the UnityFramework linker flags, and reports an error if the TapMind Swift package is missing.
    /// The External Dependency Manager adds the package itself (see AdPubDependencies.xml), but a Swift package cannot
    /// set this flag. AppLovin MAX finds the adapter class by name at runtime, so without -ObjC the
    /// linker drops the class and MAX cannot load it.
    /// </summary>
    internal static class PostProcessIOS
    {
        private const string LinkerFlags = "OTHER_LDFLAGS";
        private const string ObjCFlag = "-ObjC";
        private const string PackageUrl = "https://github.com/tapmind-tech/TapMind-CA-Applovin-iOS.git";

        // Runs after the External Dependency Manager adds Swift packages (35).
        [PostProcessBuild(45)]
        private static void ConfigureXcodeProject(BuildTarget target, string buildPath)
        {
            if (target != BuildTarget.iOS)
                return;

            string projectPath = PBXProject.GetPBXProjectPath(buildPath);

            // Older External Dependency Manager versions ignore Swift packages without any message.
            if (!File.ReadAllText(projectPath).Contains(PackageUrl))
            {
                Debug.LogError("[TapMind] The TapMind iOS adapter was not added to the Xcode project, so TapMind ads " +
                    "will not load. Use com.google.external-dependency-manager 1.2.189 or higher (or " +
                    "com.unity.external-dependency-manager 2.1.0 or higher), and turn on Swift Package Manager in its " +
                    "iOS Resolver settings.");
                return;
            }

            var project = new PBXProject();
            project.ReadFromFile(projectPath);

            // Remove then add, so an "Append" build does not list the flag twice.
            project.UpdateBuildProperty(project.GetUnityFrameworkTargetGuid(), LinkerFlags,
                new[] { ObjCFlag }, new[] { ObjCFlag });

            project.WriteToFile(projectPath);
        }
    }
}
#endif
