using UnityEngine;

namespace Core.ScreenManagement.View
{
    /// <summary>
    /// Базовый класс для вью.
    /// </summary>
    public abstract class BaseScreenView : MonoBehaviour, IScreenView
    {
        public GameObject GameObject => gameObject;

        public void SetActive(bool active)
        {
            gameObject.SetActive(active);
        }
    }
}
