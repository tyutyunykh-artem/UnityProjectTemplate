using Cysharp.Threading.Tasks;

namespace Core.Localization
{
    /// <summary>
    /// Интерфейс для сервиса локализации.
    /// </summary>
    public interface ILocalizationService
    {
        public UniTask<string> GetString(string table, string alias);
    }
}
