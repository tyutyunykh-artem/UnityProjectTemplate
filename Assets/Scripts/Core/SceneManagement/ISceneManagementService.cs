using Cysharp.Threading.Tasks;

namespace Core.SceneManagement
{
    /// <summary>
    /// Интерфейс сервиса перехода между сценами.
    /// </summary>
    public interface ISceneManagementService
    {
        public UniTask LoadSceneAsync(string sceneName);
    }
}
