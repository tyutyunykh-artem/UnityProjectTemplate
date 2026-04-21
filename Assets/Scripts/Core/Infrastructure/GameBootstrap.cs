using Core.ScreenManagement;
using Cysharp.Threading.Tasks;
using Game.Screens.MainScreen;
using VContainer;
using VContainer.Unity;

namespace Core.Infrastructure
{
    /// <summary>
    /// Точка входа в игру.
    /// </summary>
    public class GameBootstrap : IStartable
    {
        [Inject] private readonly IScreenManagementService _screenManagementService;

        public void Start()
        {
            _screenManagementService.OpenAsync<MainScreenPresenter>().Forget();
        }
    }
}
