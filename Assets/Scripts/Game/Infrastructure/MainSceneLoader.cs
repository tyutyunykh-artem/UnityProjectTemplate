using Core.ScreenManagement;
using Cysharp.Threading.Tasks;
using Game.Screens.MainScreen;
using VContainer;
using VContainer.Unity;

namespace Game.Infrastructure
{
    /// <summary>
    /// Точка входа главной сцены.
    /// </summary>
    public class MainSceneLoader : IStartable
    {
        [Inject] private readonly IScreenManagementService _screenManagementService;

        public void Start()
        {
            _screenManagementService.OpenAsync<MainScreenPresenter>().Forget();
        }
    }
}
