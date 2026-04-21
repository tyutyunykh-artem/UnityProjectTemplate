using Core.ScreenManagement.View;
using Cysharp.Threading.Tasks;
using System;

namespace Core.ScreenManagement.Presenter
{
    /// <summary>
    /// Базовый интерфейс для презентера.
    /// </summary>
    public interface IScreenPresenter : IDisposable
    {
        public IScreenView ScreenView { get; }
        public void SetView(IScreenView view);
        public UniTask BeforeShow();
        public UniTask AfterHide();
    }
}
