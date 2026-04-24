using Core.ScreenManagement.Config;
using Core.ScreenManagement.Presenter;
using Core.ScreenManagement.View;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VContainer;
using Object = UnityEngine.Object;

namespace Core.ScreenManagement
{
    /// <summary>
    /// Сервис управления экранами.
    /// </summary>
    public class ScreenManagementService : IScreenManagementService
    {
        [Inject] private readonly IObjectResolver _objectResolver;
        [Inject] private readonly ScreensConfig _screensConfig;
        [Inject] private readonly ScreenRoot _screenRoot;

        private readonly List<IScreenPresenter> _openScreens = new();
        private readonly Dictionary<Type, Type> _viewTypeCache = new();

        public IScreenPresenter ActiveScreen => _openScreens.Count > 0 ? _openScreens[^1] : null;
        public IReadOnlyList<IScreenPresenter> OpenScreens => _openScreens;

        public async UniTask OpenAsync<TPresenter>() where TPresenter : class, IScreenPresenter
        {
            Type presenterType = typeof(TPresenter);
            if (_openScreens.Any(p => p.GetType() == presenterType))
            {
                Debug.LogWarning($"[ScreenManagementService.OpenAsync] Screen of type {presenterType.Name} is already open");
                return;
            }

            TPresenter presenter = _objectResolver.Resolve<TPresenter>();
            await ShowPresenter(presenter);
        }

        public async UniTask OpenAsync<TPresenter, TParams>(TParams parameters) where TPresenter : class, IScreenPresenterWithParams<TParams>
        {
            Type presenterType = typeof(TPresenter);
            if (_openScreens.Any(p => p.GetType() == presenterType))
            {
                Debug.LogWarning($"[ScreenManagementService.OpenAsync] Screen of type {presenterType.Name} is already open");
                return;
            }

            TPresenter presenter = _objectResolver.Resolve<TPresenter>();
            presenter.Params = parameters;
            await ShowPresenter(presenter);
        }

        public async UniTask CloseAsync<TPresenter>() where TPresenter : class, IScreenPresenter
        {
            IScreenPresenter presenter = FindOpenPresenter<TPresenter>();
            if (presenter == null)
            {
                return;
            }

            await HidePresenter(presenter);
        }

        public async UniTask CloseAllAsync()
        {
            List<IScreenPresenter> screensToClose = new List<IScreenPresenter>(_openScreens);

            for (int i = screensToClose.Count - 1; i >= 0; i--)
            {
                try
                {
                    await HidePresenter(screensToClose[i]);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[ScreenManagementService.CloseAllAsync] Failed to close {screensToClose[i].GetType().Name}:\n{ex}");
                }
            }
        }

        private async UniTask ShowPresenter(IScreenPresenter presenter)
        {
            IScreenView view = CreateView(presenter);
            presenter.SetView(view);

            try
            {
                await presenter.BeforeShow();
            }
            catch (Exception ex)
            {
                Object.Destroy(view.GameObject);
                Debug.LogError($"[ScreenManagementService.ShowPresenter] Error in {presenter.GetType().Name}.BeforeShow():\n{ex}");
                throw;
            }

            view.SetActive(true);
            _openScreens.Add(presenter);
        }

        private async UniTask HidePresenter(IScreenPresenter presenter)
        {
            presenter.ScreenView.SetActive(false);

            try
            {
                await presenter.AfterHide();
            }
            catch (Exception ex)
            {
                Debug.LogError($"[ScreenManagementService.HidePresenter] Error in {presenter.GetType().Name}.AfterHide():\n{ex}");
            }

            presenter.Dispose();
            _openScreens.Remove(presenter);

            if (presenter.ScreenView?.GameObject != null)
            {
                Object.Destroy(presenter.ScreenView.GameObject);
            }
        }

        private IScreenView CreateView(IScreenPresenter presenter)
        {
            Type viewType = GetViewType(presenter.GetType());
            GameObject prefab = _screensConfig.GetPrefabForType(viewType);

            GameObject instance = Object.Instantiate(prefab, _screenRoot.transform);
            
            if (!instance.TryGetComponent<IScreenView>(out IScreenView view))
            {
                Object.Destroy(instance);
                throw new InvalidOperationException($"[ScreenManagementService.CreateView] Prefab {prefab.name} does not contain an IScreenView component");
            }

            return view;
        }

        private IScreenPresenter FindOpenPresenter<TPresenter>() where TPresenter : class, IScreenPresenter
        {
            for (int i = _openScreens.Count - 1; i >= 0; i--)
            {
                if (_openScreens[i] is TPresenter presenter)
                {
                    return presenter;
                }
            }

            return null;
        }

        private Type GetViewType(Type presenterType)
        {
            if (_viewTypeCache.TryGetValue(presenterType, out Type cached))
            {
                return cached;
            }

            Type current = presenterType;
            while (current != null && current != typeof(object))
            {
                if (current.IsGenericType)
                {
                    Type definition = current.GetGenericTypeDefinition();

                    if (definition == typeof(BaseScreenPresenter<>) || definition == typeof(BaseScreenPresenterWithParams<,>))
                    {
                        Type viewType = current.GetGenericArguments()[0];
                        _viewTypeCache[presenterType] = viewType;
                        return viewType;
                    }
                }

                current = current.BaseType;
            }

            throw new InvalidOperationException($"[ScreenManagementService.GetViewType] Cannot determine view type for presenter {presenterType.Name}");
        }
    }
}
