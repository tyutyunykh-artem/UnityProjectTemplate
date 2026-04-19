using Cysharp.Threading.Tasks;
using UnityEngine.Localization.Settings;

namespace Core.Localization
{
    /// <summary>
    /// Сервис локализации.
    /// </summary>
    public class LocalizationService : ILocalizationService
    {
        public async UniTask<string> GetString(string table, string alias)
        {
            string localizedString = await LocalizationSettings.StringDatabase.GetLocalizedStringAsync(table, alias).Task;
            return localizedString;
        }
    }
}
