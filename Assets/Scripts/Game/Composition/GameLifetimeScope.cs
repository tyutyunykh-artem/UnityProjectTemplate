using Core.AssetManagement;
using Core.Localization;
using Core.SceneManagement;
using Core.ScreenManagement.Config;
using Game.DebugTools;
using Game.Infrastructure;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Composition
{
    /// <summary>
    /// Корневой контейнер для регистрации зависимостей приложения.
    /// </summary>
    public class GameLifetimeScope : LifetimeScope
    {
        [SerializeField] private ScreensConfig _screensConfig;

        protected override void Awake()
        {
            DontDestroyOnLoad(gameObject);
            base.Awake();
        }

        protected override void Configure(IContainerBuilder builder)
        {
            RegisterServices(builder);
            RegisterScreens(builder);
            RegisterEntryPoints(builder);
        }

        private void RegisterServices(IContainerBuilder builder)
        {
            builder.Register<IAssetManagementService, AssetManagementService>(Lifetime.Singleton);
            builder.Register<ILocalizationService, LocalizationService>(Lifetime.Singleton);
            builder.Register<ISceneManagementService, SceneManagementService>(Lifetime.Singleton);
        }

        private void RegisterScreens(IContainerBuilder builder)
        {
            builder.RegisterInstance(_screensConfig);
        }

        private void RegisterEntryPoints(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<BootstrapSceneLoader>();

#if UNITY_EDITOR || CHEATS
            builder.RegisterEntryPoint<DebugCommands>();
#endif
        }
    }
}
