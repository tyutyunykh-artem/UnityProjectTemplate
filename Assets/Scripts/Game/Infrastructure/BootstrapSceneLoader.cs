using Core.SceneManagement;
using Cysharp.Threading.Tasks;
using VContainer;
using VContainer.Unity;

namespace Game.Infrastructure
{
    /// <summary>
    /// Точка входа Bootstrap сцены.
    /// </summary>
    public class BootstrapSceneLoader : IStartable
    {
        [Inject] private readonly ISceneManagementService _sceneManagementService;

        public void Start()
        {
            _sceneManagementService.LoadSceneAsync(SceneNames.Main).Forget();
        }
    }
}
