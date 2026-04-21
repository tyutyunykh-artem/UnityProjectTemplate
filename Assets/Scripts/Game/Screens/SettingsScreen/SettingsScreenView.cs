using Core.ScreenManagement.View;
using R3;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Screens.SettingsScreen
{
    /// <summary>
    /// Вью экрана настроек.
    /// </summary>
    public class SettingsScreenView : BaseScreenView
    {
        [SerializeField] private Button _backButton;

        public Observable<Unit> OnBackClick => _backButton.OnClickAsObservable();
    }
}
