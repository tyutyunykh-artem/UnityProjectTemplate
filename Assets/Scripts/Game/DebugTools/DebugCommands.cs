#if UNITY_EDITOR || CHEATS
using IngameDebugConsole;
using System;
using UnityEngine;
using VContainer.Unity;

namespace Game.DebugTools
{
    /// <summary>
    /// Команды отладочной консоли. Есть только в редакторе и в сборке с символом CHEATS.
    /// </summary>
    public class DebugCommands : IStartable, IDisposable
    {
        private const string TestCommand = "test";

        public void Start()
        {
            DebugLogConsole.AddCommand(TestCommand, "Test", Test);
        }

        private void Test()
        {
            Debug.Log($"[DebugCommands.Test] Test command executed");
        }

        public void Dispose()
        {
            DebugLogConsole.RemoveCommand(TestCommand);
        }
    }
}
#endif
