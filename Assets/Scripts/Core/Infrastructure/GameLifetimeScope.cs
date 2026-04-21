using Core.AssetManagement;
using Core.Localization;
using Core.ScreenManagement;
using Core.ScreenManagement.Config;
using Game.Screens.MainScreen;
using Game.Screens.SettingsScreen;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Core.Infrastructure
{
    /// <summary>
    /// Корневой контейнер для регистрации зависимостей приложения.
    /// </summary>
    public class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private ScreensConfig _screensConfig;

        protected override void Configure(IContainerBuilder builder)
        {
            RegisterServices(builder);
            RegisterScreens(builder);
            RegisterEntryPoints(builder);
        }

        private void RegisterServices(IContainerBuilder builder)
        {
            builder.Register<ILocalizationService, LocalizationService>(Lifetime.Singleton);
            builder.Register<IAssetManagementService, AssetManagementService>(Lifetime.Singleton);
            builder.Register<IScreenManagementService, ScreenManagementService>(Lifetime.Singleton);
        }

        private void RegisterScreens(IContainerBuilder builder)
        {
            builder.RegisterInstance(_screensConfig);
            builder.RegisterComponentInHierarchy<ScreenRoot>();

            builder.Register<MainScreenPresenter>(Lifetime.Transient);
            builder.Register<SettingsScreenPresenter>(Lifetime.Transient);
        }

        private void RegisterEntryPoints(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<GameBootstrap>();
        }
    }
}
