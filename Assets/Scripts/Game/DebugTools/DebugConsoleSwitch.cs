using UnityEngine;

namespace Game.DebugTools
{
    /// <summary>
    /// Удаляет отладочную консоль при запуске в сборке без символа CHEATS.
    /// </summary>
    public class DebugConsoleSwitch : MonoBehaviour
    {
#if !(UNITY_EDITOR || CHEATS)
        private void Awake()
        {
            Destroy(gameObject);
        }
#endif
    }
}
