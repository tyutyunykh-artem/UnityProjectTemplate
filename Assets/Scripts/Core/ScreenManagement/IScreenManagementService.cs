using Core.ScreenManagement.Presenter;
using Cysharp.Threading.Tasks;
using System.Collections.Generic;

namespace Core.ScreenManagement
{
    /// <summary>
    /// Интерфейс для сервиса управления экранами.
    /// </summary>
    public interface IScreenManagementService
    {
        public IScreenPresenter ActiveScreen { get; }
        public IReadOnlyList<IScreenPresenter> OpenScreens { get; }

        public UniTask OpenAsync<TPresenter>() where TPresenter : class, IScreenPresenter;
        public UniTask OpenAsync<TPresenter, TParams>(TParams parameters) where TPresenter : class, IScreenPresenterWithParams<TParams>;
        public UniTask CloseAsync<TPresenter>() where TPresenter : class, IScreenPresenter;
        public UniTask CloseAllAsync();
    }
}
