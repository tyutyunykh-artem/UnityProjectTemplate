using Core.ScreenManagement.View;
using Cysharp.Threading.Tasks;
using System;

namespace Core.ScreenManagement.Presenter
{
    /// <summary>
    /// Базовый класс для презентера.
    /// </summary>
    public abstract class BaseScreenPresenter<TView> : IScreenPresenter where TView : class, IScreenView
    {
        public IScreenView ScreenView { get; private set; }

        protected TView View { get; private set; }

        public void SetView(IScreenView view)
        {
            View = view as TView;

            if (View == null)
            {
                throw new ArgumentException($"[BaseScreenPresenter.SetView] View must be of type {typeof(TView)}", nameof(view));
            }

            ScreenView = view;
        }

        public abstract UniTask BeforeShow();

        public virtual UniTask AfterHide()
        {
            return UniTask.CompletedTask;
        }

        public virtual void Dispose()
        {
            
        }
    }
}
