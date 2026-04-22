using Core.ScreenManagement;
using Game.Infrastructure;
using Game.Screens.GameScreen;
using VContainer;
using VContainer.Unity;

namespace Core.Infrastructure
{
    /// <summary>
    /// Контейнер для регистрации зависимостей игровой сцены.
    /// </summary>
    public class GameSceneLifetimeScope : LifetimeScope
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

            builder.Register<GameScreenPresenter>(Lifetime.Transient);
        }

        private void RegisterEntryPoints(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<GameSceneLoader>();
        }
    }
}
