using Core.AssetManagement;
using Core.Localization;
using Core.SceneManagement;
using Core.ScreenManagement;
using Core.ScreenManagement.Presenter;
using Cysharp.Threading.Tasks;
using Game.Screens.SettingsScreen;
using R3;
using System;
using UnityEngine;
using VContainer;

namespace Game.Screens.MainScreen
{
    /// <summary>
    /// Презентер главного экрана.
    /// </summary>
    public class MainScreenPresenter : BaseScreenPresenter<MainScreenView>
    {
        [Inject] private readonly IScreenManagementService _screenManagementService;
        [Inject] private readonly ISceneManagementService _sceneManagementService;
        [Inject] private readonly IAssetManagementService _assetManagementService;
        [Inject] private readonly ILocalizationService _localizationService;

        private CompositeDisposable _disposables;

        public override async UniTask BeforeShow()
        {
            _disposables = new CompositeDisposable();

            View.OnSettingsClick
                .Subscribe(_ => OpenSettingsScreen())
                .AddTo(_disposables);

            View.OnPlayClick
                .Subscribe(_ => LoadGameScene())
                .AddTo(_disposables);

            _localizationService.OnLocaleChanged
                .Subscribe(_ => LoadMainScreenText().Forget())
                .AddTo(_disposables);

            await UniTask.WhenAll(LoadMainScreenIcon(), LoadMainScreenText());
        }

        private void OpenSettingsScreen()
        {
            _screenManagementService.OpenAsync<SettingsScreenPresenter>().Forget();
        }

        private void LoadGameScene()
        {
            _sceneManagementService.LoadSceneAsync(SceneNames.Game).Forget();
        }

        private async UniTask LoadMainScreenIcon()
        {
            try
            {
                Sprite mainScreenIcon = await _assetManagementService.Load<Sprite>("PlaceholderIcon");
                View.SetMainScreenIcon(mainScreenIcon);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[MainScreenPresenter.LoadMainScreenIcon] Failed to load icon, exception:\n{ex}");
            }
        }

        private async UniTask LoadMainScreenText()
        {
            string localizedText = await _localizationService.GetString(LocalizationTables.CommonTable, LocalizationKeys.MainScreenText);
            View.SetMainScreenText(localizedText);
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
