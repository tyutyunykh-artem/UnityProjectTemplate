using Core.ScreenManagement.View;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Core.ScreenManagement.Config
{
    /// <summary>
    /// Конфиг с префабами экранов.
    /// </summary>
    [CreateAssetMenu(fileName = "ScreensConfig", menuName = "Configs/ScreensConfig")]
    public class ScreensConfig : ScriptableObject
    {
        [SerializeField] private List<GameObject> _prefabs = new();

        private Dictionary<Type, GameObject> _prefabsCache;

        public GameObject GetPrefabForType(Type type)
        {
            BuildPrefabsCache();

            if (_prefabsCache.TryGetValue(type, out GameObject prefab))
            {
                return prefab;
            }

            throw new InvalidOperationException($"[ScreensConfig.GetPrefabForType] No prefab found for type {type.Name}");
        }

        private void BuildPrefabsCache()
        {
            if (_prefabsCache != null)
            {
                return;
            }

            _prefabsCache = new Dictionary<Type, GameObject>();

            foreach (GameObject prefab in _prefabs)
            {
                if (prefab == null)
                {
                    Debug.LogWarning($"[ScreensConfig.BuildPrefabsCache] Null prefab in screens config");
                    continue;
                }

                if (prefab.TryGetComponent<IScreenView>(out IScreenView view))
                {
                    Type viewType = view.GetType();

                    if (_prefabsCache.ContainsKey(viewType))
                    {
                        Debug.LogWarning($"[ScreensConfig.BuildPrefabsCache] Duplicate for type {viewType.Name}");
                        continue;
                    }

                    _prefabsCache[viewType] = prefab;
                }
                else
                {
                    Debug.LogWarning($"[ScreensConfig.BuildPrefabsCache] Prefab {prefab.name} does not contain IScreenView component");
                }
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            _prefabsCache = null;
        }
#endif
    }
}
