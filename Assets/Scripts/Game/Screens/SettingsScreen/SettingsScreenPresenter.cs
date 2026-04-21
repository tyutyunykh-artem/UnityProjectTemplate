using Core.ScreenManagement;
using Core.ScreenManagement.Presenter;
using Cysharp.Threading.Tasks;
using R3;
using VContainer;

namespace Game.Screens.SettingsScreen
{
    /// <summary>
    /// Презентер экрана настроек.
    /// </summary>
    public class SettingsScreenPresenter : BaseScreenPresenter<SettingsScreenView>
    {
        [Inject] private readonly IScreenManagementService _screenManagementService;

        private CompositeDisposable _disposables;

        public override UniTask BeforeShow()
        {
            _disposables = new CompositeDisposable();

            View.OnBackClick
                .Subscribe(_ => CloseScreen())
                .AddTo(_disposables);

            return UniTask.CompletedTask;
        }

        private void CloseScreen()
        {
            _screenManagementService.CloseAsync<SettingsScreenPresenter>().Forget();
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
