using UnityEngine;

namespace Core.ScreenManagement.View
{
    /// <summary>
    /// Базовый интерфейс для вью.
    /// </summary>
    public interface IScreenView
    {
        public GameObject GameObject { get; }
        public void SetActive(bool active);
    }
}
