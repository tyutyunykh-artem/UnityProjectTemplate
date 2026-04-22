using Core.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Editor
{
    /// <summary>
    /// Гарантирует запуск с BootstrapScene вне зависимости от открытой сцены в редакторе.
    /// </summary>
    public static class GameInitializer
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            if (SceneManager.GetActiveScene().name != SceneNames.Bootstrap)
            {
                SceneManager.LoadScene(SceneNames.Bootstrap);
            }
        }
    }
}
