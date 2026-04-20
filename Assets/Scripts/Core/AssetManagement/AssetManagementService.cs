using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Core.AssetManagement
{
    /// <summary>
    /// Сервис управления ассетами.
    /// </summary>
    public class AssetManagementService : IAssetManagementService
    {
        private readonly Dictionary<(string Key, Type Type), AsyncOperationHandle> _assetRequests = new();

        public async UniTask<T> Load<T>(string key) where T : class
        {
            (string, Type) cacheKey = (key, typeof(T));

            if (_assetRequests.TryGetValue(cacheKey, out AsyncOperationHandle cachedAssetRequest))
            {
                AsyncOperationHandle<T> typedCachedAssetRequest = cachedAssetRequest.Convert<T>();

                if (!typedCachedAssetRequest.IsDone)
                {
                    await typedCachedAssetRequest.ToUniTask();
                }
                    
                if (typedCachedAssetRequest.Status == AsyncOperationStatus.Succeeded)
                {
                    return typedCachedAssetRequest.Result;
                }

                _assetRequests.Remove(cacheKey);
                Addressables.Release(cachedAssetRequest);
            }

            AsyncOperationHandle<T> assetRequest = Addressables.LoadAssetAsync<T>(key);
            _assetRequests[cacheKey] = assetRequest;

            try
            {
                T result = await assetRequest.ToUniTask();
                return result;
            }
            catch (Exception ex)
            {
                _assetRequests.Remove(cacheKey);

                if (assetRequest.IsValid())
                {
                    Addressables.Release(assetRequest);
                }

                Debug.LogError($"[{nameof(AssetManagementService)}.{nameof(Load)}] Failed to load asset with key: {key}, exception: \n{ex}");
                throw;
            }
        }

        public void Release(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            List<(string, Type)> keysToRemove = new List<(string Key, Type Type)>();

            foreach (KeyValuePair<(string Key, Type Type), AsyncOperationHandle> request in _assetRequests)
            {
                if (request.Key.Key == key)
                {
                    if (request.Value.IsValid())
                    {
                        Addressables.Release(request.Value);
                    }

                    keysToRemove.Add(request.Key);
                }
            }

            foreach ((string, Type) cacheKey in keysToRemove)
            {
                _assetRequests.Remove(cacheKey);
            }
        }

        public void ReleaseAll()
        {
            foreach (AsyncOperationHandle cachedAssetRequest in _assetRequests.Values)
            {
                if (cachedAssetRequest.IsValid())
                {
                    Addressables.Release(cachedAssetRequest);
                }
            }

            _assetRequests.Clear();
        }

        public void Dispose()
        {
            ReleaseAll();
        }
    }
}
