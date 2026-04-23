using Core.ScreenManagement.View;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Screens.MainScreen
{
    /// <summary>
    /// Вью главного экрана.
    /// </summary>
    public class MainScreenView : BaseScreenView
    {
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _playButton;
        [SerializeField] private Image _mainScreenIcon;
        [SerializeField] private TMP_Text _mainScreenText;

        public Observable<Unit> OnSettingsClick => _settingsButton.OnClickAsObservable();
        public Observable<Unit> OnPlayClick => _playButton.OnClickAsObservable();

        public void SetMainScreenIcon(Sprite icon)
        {
            _mainScreenIcon.sprite = icon;
        }

        public void SetMainScreenText(string text)
        {
            _mainScreenText.text = text;
        }
    }
}
