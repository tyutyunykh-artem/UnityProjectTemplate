using Core.ScreenManagement.View;

namespace Core.ScreenManagement.Presenter
{
    /// <summary>
    /// Базовый класс для презентера с параметрами.
    /// </summary>
    public abstract class BaseScreenPresenterWithParams<TView, TParams> : BaseScreenPresenter<TView>, IScreenPresenterWithParams<TParams> where TView : class, IScreenView
    {
        public TParams Params { get; set; }
    }
}
