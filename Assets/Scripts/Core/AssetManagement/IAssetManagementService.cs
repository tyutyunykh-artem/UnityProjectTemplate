using Cysharp.Threading.Tasks;
using System;

namespace Core.AssetManagement
{
    /// <summary>
    /// Интерфейс для сервиса управления ассетами.
    /// </summary>
    public interface IAssetManagementService : IDisposable
    {
        public UniTask<T> Load<T>(string key) where T : class;

        public void Release(string key);
        public void ReleaseAll();
    }
}
