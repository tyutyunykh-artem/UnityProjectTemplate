using Core.AssetManagement;
using Core.Localization;
using VContainer;
using VContainer.Unity;

namespace Core.Infrastructure
{
    /// <summary>
    /// Корневой контейнер для регистрации зависимостей приложения.
    /// </summary>
    public class GameLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            RegisterServices(builder);
        }

        private void RegisterServices(IContainerBuilder builder)
        {
            builder.Register<ILocalizationService, LocalizationService>(Lifetime.Singleton);
            builder.Register<IAssetManagementService, AssetManagementService>(Lifetime.Singleton);
        }
    }
}
