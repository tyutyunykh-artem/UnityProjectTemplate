using Core.ScreenManagement;
using Game.Infrastructure;
using Game.Screens.MainScreen;
using Game.Screens.SettingsScreen;
using VContainer;
using VContainer.Unity;

namespace Core.Infrastructure
{
    /// <summary>
    /// Контейнер для регистрации зависимостей главной сцены.
    /// </summary>
    public class MainSceneLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            RegisterServices(builder);
            RegisterScreens(builder);
            RegisterEntryPoints(builder);
        }

        private void RegisterServices(IContainerBuilder builder)
        {
            builder.Register<IScreenManagementService, ScreenManagementService>(Lifetime.Scoped);
        }

        private void RegisterScreens(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<ScreenRoot>();

            builder.Register<MainScreenPresenter>(Lifetime.Transient);
            builder.Register<SettingsScreenPresenter>(Lifetime.Transient);
        }

        private void RegisterEntryPoints(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<MainSceneLoader>();
        }
    }
}
