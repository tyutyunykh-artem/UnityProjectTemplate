using Core.ScreenManagement;
using Cysharp.Threading.Tasks;
using Game.Screens.GameScreen;
using VContainer;
using VContainer.Unity;

namespace Game.Infrastructure
{
    /// <summary>
    /// Точка входа игровой сцены.
    /// </summary>
    public class GameSceneLoader : IStartable
    {
        [Inject] private readonly IScreenManagementService _screenManagementService;

        public void Start()
        {
            _screenManagementService.OpenAsync<GameScreenPresenter>().Forget();
        }
    }
}
