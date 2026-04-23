using Cysharp.Threading.Tasks;
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Core.SceneManagement
{
    /// <summary>
    /// Сервис перехода между сценами.
    /// </summary>
    public class SceneManagementService : ISceneManagementService
    {
        public async UniTask LoadSceneAsync(string sceneName)
        {
            try
            {
                await SceneManager.LoadSceneAsync(sceneName);
                Debug.Log($"[SceneManagement.LoadSceneAsync] Scene loaded: {sceneName}");
            }
            catch (Exception ex)
            {
                Debug.LogError($"[SceneManagement.LoadSceneAsync] Failed to load scene: {sceneName}, exception:\n{ex}");
                throw;
            }
        }
    }
}
