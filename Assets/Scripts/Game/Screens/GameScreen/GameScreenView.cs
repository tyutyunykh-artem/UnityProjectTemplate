using Core.ScreenManagement.View;
using R3;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Screens.GameScreen
{
    /// <summary>
    /// Вью игрового экрана.
    /// </summary>
    public class GameScreenView : BaseScreenView
    {
        [SerializeField] private Button _backButton;

        public Observable<Unit> OnBackClick => _backButton.OnClickAsObservable();
    }
}
