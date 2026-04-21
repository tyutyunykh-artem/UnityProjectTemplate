namespace Core.ScreenManagement.Presenter
{
    /// <summary>
    /// Базовый интерфейс для презентера с параметрами.
    /// </summary>
    public interface IScreenPresenterWithParams<TParams> : IScreenPresenter
    {
        TParams Params { get; set; }
    }
}
