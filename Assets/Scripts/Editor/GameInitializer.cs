using UnityEditor;
using UnityEditor.SceneManagement;

namespace Editor
{
    /// <summary>
    /// Гарантирует запуск с BootstrapScene вне зависимости от открытой сцены в редакторе.
    /// </summary>
    [InitializeOnLoad]
    public static class GameInitializer
    {
        private const string BootstrapScenePath = "Assets/Scenes/BootstrapScene.unity";

        static GameInitializer()
        {
            SceneAsset bootstrap = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootstrapScenePath);

            if (bootstrap == null)
            {
                UnityEngine.Debug.LogWarning($"[GameInitializer] Bootstrap scene not found at {BootstrapScenePath}");
                return;
            }

            EditorSceneManager.playModeStartScene = bootstrap;
        }
    }
}
