using Core.SceneManagement;
using Core.ScreenManagement.Presenter;
using Cysharp.Threading.Tasks;
using R3;
using VContainer;

namespace Game.Screens.GameScreen
{
    /// <summary>
    /// Презентер игрового экрана.
    /// </summary>
    public class GameScreenPresenter : BaseScreenPresenter<GameScreenView>
    {
        [Inject] private readonly ISceneManagementService _sceneManagementService;

        private CompositeDisposable _disposables;

        public override UniTask BeforeShow()
        {
            _disposables = new CompositeDisposable();

            View.OnBackClick
                .Subscribe(_ => OnBackClicked())
                .AddTo(_disposables);

            return UniTask.CompletedTask;
        }

        private void OnBackClicked()
        {
            _sceneManagementService.LoadSceneAsync(SceneNames.Main).Forget();
        }

        public override UniTask AfterHide()
        {
            return UniTask.CompletedTask;
        }

        public override void Dispose()
        {
            _disposables?.Dispose();
        }
    }
}
