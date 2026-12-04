using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using MCPForUnity.Editor.Services;

namespace Editor
{
    /// <summary>
    /// Автозапуск моста Unity MCP при открытии редактора.
    /// </summary>
    [InitializeOnLoad]
    internal static class UnityMcpAutoConnect
    {
        static UnityMcpAutoConnect()
        {
            if (Application.isBatchMode)
            {
                return;
            }
            Environment.SetEnvironmentVariable("UNITY_MCP_STATUS_DIR", Path.GetFullPath(Path.Combine(Application.dataPath, "../.unity-mcp/status")));
            EditorApplication.delayCall += Connect;
        }

        private static async void Connect()
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                EditorApplication.delayCall += Connect;
                return;
            }
            try
            {
                EditorConfigurationCache.Instance.SetUseHttpTransport(false);
                bool connected = MCPServiceLocator.Bridge.IsRunning || await MCPServiceLocator.Bridge.StartAsync();
                ConnectionState state = new ConnectionState
                {
                    ready = connected,
                    projectPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..")),
                    unityVersion = Application.unityVersion,
                    port = MCPServiceLocator.Bridge.CurrentPort
                };
                string directory = Path.Combine(Application.dataPath, "..", ".unity-mcp");
                Directory.CreateDirectory(directory);
                File.WriteAllText(Path.Combine(directory, "editor-ready.json"), JsonUtility.ToJson(state, true));
                Debug.Log("[UnityMcpAutoConnect.Connect] Bridge " + (connected ? "ready" : "failed"));
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        [Serializable]
        private class ConnectionState
        {
            public bool ready;
            public string projectPath;
            public string unityVersion;
            public int port;
        }
    }
}
