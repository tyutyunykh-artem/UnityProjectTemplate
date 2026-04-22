using Cysharp.Threading.Tasks;
using R3;
using UnityEngine.Localization;

namespace Core.Localization
{
    /// <summary>
    /// Интерфейс для сервиса локализации.
    /// </summary>
    public interface ILocalizationService
    {
        public Observable<Locale> OnLocaleChanged { get; }

        public UniTask<string> GetString(string table, string alias);
    }
}
