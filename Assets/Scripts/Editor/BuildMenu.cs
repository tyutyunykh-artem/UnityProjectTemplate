using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Editor
{
    /// <summary>
    /// Меню сборки Android: с отладочной консолью и командами (символ CHEATS) или релизная без них. APK с именем папки проекта кладётся в папку Builds рядом с проектом.
    /// </summary>
    public static class BuildMenu
    {
        private const string BuildsFolderName = "Builds";
        private const string CheatsDefine = "CHEATS";

        [MenuItem("Tools/Build/Android (Cheats)")]
        private static void BuildCheats()
        {
            Build("Cheats", new[] { CheatsDefine });
        }

        [MenuItem("Tools/Build/Android (Release)")]
        private static void BuildRelease()
        {
            Build("Release", new string[0]);
        }

        private static void Build(string buildType, string[] defines)
        {
            string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", BuildsFolderName));
            Directory.CreateDirectory(folder);
            string projectFolderName = Directory.GetParent(Application.dataPath).Name;
            string path = Path.Combine(folder, $"{projectFolderName}_{buildType}.apk");

            bool buildAppBundle = EditorUserBuildSettings.buildAppBundle;
            AndroidCreateSymbols createSymbols = EditorUserBuildSettings.androidCreateSymbols;
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.androidCreateSymbols = AndroidCreateSymbols.Disabled;

            try
            {
                BuildPlayerOptions options = new BuildPlayerOptions
                {
                    scenes = GetEnabledScenes(),
                    locationPathName = path,
                    target = BuildTarget.Android,
                    targetGroup = BuildTargetGroup.Android,
                    options = BuildOptions.CompressWithLz4,
                    extraScriptingDefines = defines
                };

                BuildReport report = BuildPipeline.BuildPlayer(options);

                if (report.summary.result == BuildResult.Succeeded)
                {
                    Debug.Log($"[BuildMenu.Build] Build succeeded: {path}");
                    EditorUtility.RevealInFinder(path);
                }
                else
                {
                    Debug.LogError($"[BuildMenu.Build] Build {report.summary.result}, errors: {report.summary.totalErrors}");
                }
            }
            finally
            {
                EditorUserBuildSettings.buildAppBundle = buildAppBundle;
                EditorUserBuildSettings.androidCreateSymbols = createSymbols;
            }
        }

        private static string[] GetEnabledScenes()
        {
            List<string> scenes = new List<string>();

            foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            {
                if (scene.enabled)
                {
                    scenes.Add(scene.path);
                }
            }

            return scenes.ToArray();
        }
    }
}
