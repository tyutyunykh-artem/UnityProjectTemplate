using Cysharp.Threading.Tasks;
using R3;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Core.Localization
{
    /// <summary>
    /// Сервис локализации.
    /// </summary>
    public class LocalizationService : ILocalizationService
    {
        public Observable<Locale> OnLocaleChanged { get; }

        public LocalizationService()
        {
            OnLocaleChanged = Observable.FromEvent<Locale>(
                handler => LocalizationSettings.SelectedLocaleChanged += handler,
                handler => LocalizationSettings.SelectedLocaleChanged -= handler
            );
        }

        public async UniTask<string> GetString(string table, string alias)
        {
            string localizedString = await LocalizationSettings.StringDatabase.GetLocalizedStringAsync(table, alias).Task;
            return localizedString;
        }
    }
}
