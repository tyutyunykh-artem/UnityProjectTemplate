# UnityProjectTemplate
Шаблон Unity проекта с базовыми сервисами и установленными пакетами.

## Версия Unity
Unity 2022.3.62f3 (LTS)

## Стек
- DI-контейнер - **VContainer**  
- Async/Await - **UniTask**  
- Реактивность - **R3**  
- Реактивные коллекции - **ObservableCollections**  
- UI - **uGUI** + **TMP**  
- Анимации - **DOTween**  
- Сериализация - **Newtonsoft.Json**  
- Локализация - **Unity Localization**  
- Управление ассетами - **Addressables**  
- Словари в инспекторе - **Serialized Dictionary**  

## Архитектура
### Структура Assembly Definitions
```
Core   (Core.asmdef)    базовые сервисы
Game   (Game.asmdef)    загрузчики сцен, игровая логика, экраны
Editor (Editor.asmdef)  редакторские утилиты
```

### DI-контейнеры
- **`GameLifetimeScope`** - корневой, живёт всю сессию.
- **`MainSceneLifetimeScope` / `GameSceneLifetimeScope`** - дочерние, живут в пределах своей сцены.

### Сцены
```
BootstrapScene
  └── GameLifetimeScope (DontDestroyOnLoad)
      │ регистрирует сервисы уровня приложения
      ▼ BootstrapSceneLoader загружает Main
MainScene
  └── MainSceneLifetimeScope (child of GameLifetimeScope)
      │ регистрирует IScreenManagementService и экраны сцены
      ▼ Переход на GameScene по кнопке Play
GameScene
  └── GameSceneLifetimeScope (child of GameLifetimeScope)
      │ регистрирует IScreenManagementService и экраны сцены
      ▼ Переход на MainScene по кнопке назад
```

### MVP для экранов
- `IScreenView` / `BaseScreenView` - привязка к Unity-компонентам(`Button`, `Image`, `TMP_Text`), события пробрасываются как `Observable<T>` из R3.
- `IScreenPresenter` / `BaseScreenPresenter<TView>` - логика, DI-зависимости, работа с сервисами. Вариант с параметрами - `IScreenPresenterWithParams<TParams>` / `BaseScreenPresenterWithParams<TView, TParams>`.
- `ScreensConfig` (ScriptableObject) - конфиг «тип View - префаб».
- `IScreenManagementService` - фасад: `OpenAsync<TPresenter>()`, `OpenAsync<TPresenter, TParams>(TParams parameters)`, `CloseAsync<TPresenter>()`, `CloseAllAsync()`.

### Как добавить новый экран
1. Создать префаб с наследником `BaseScreenView` (например, `MyScreenView`), выставить на нём нужные контролы (`Button`, `Image`, `TMP_Text`).
2. Создать `MyScreenPresenter : BaseScreenPresenter<MyScreenView>`, реализовать `BeforeShow()` (подписки, начальная загрузка). Опционально переопределить `AfterHide()`.
3. Добавить префаб в `Assets/Configs/ScreensConfig.asset`.
4. Зарегистрировать презентер в нужном `SceneLifetimeScope`:
   ```csharp
   builder.Register<InventoryScreenPresenter>(Lifetime.Transient);
   ```
5. Открыть из другого презентера или загрузчика сцены:
   ```csharp
   _screenManagementService.OpenAsync<InventoryScreenPresenter>().Forget();
   ```

### Как добавить новый сервис
1. Положить `IMyService` + `MyService` в `Assets/Scripts/Core/MyService/` (или `Game/`, если сервис игровой).
2. Зарегистрировать в `GameLifetimeScope.RegisterServices` (singleton) или в scene-scope'е (scoped), в зависимости от времени жизни.
3. Инжектить у потребителя:
   ```csharp
   [Inject] private readonly IMyService _myService;
   ```

### Рабочие примеры в коде
- **Локализация** - `MainScreenPresenter` получает локализованный текст через `ILocalizationService.GetString(LocalizationTables.CommonTable, LocalizationKeys.MainScreenText)` и переподписывается на `OnLocaleChanged`, обновляя текст при смене языка. Текст кнопки Play локализован через Localize String Event.
- **Addressables** - тот же `MainScreenPresenter` подгружает спрайт иконки через `IAssetManagementService.Load<Sprite>("PlaceholderIcon")`.
- **Реактивные подписки** - все презентеры используют `CompositeDisposable` и `OnClickAsObservable()` для кнопок.

### Отладочная консоль и сборки
В `BootstrapScene` лежит In-game Debug Console (`Assets/Plugins/IngameDebugConsole`). Консольные команды (читы) есть в редакторе и в сборке с символом `CHEATS`.
- Сборка - меню **Tools → Build**: `Android (Cheats)` с консолью и командами, `Android (Release)` без них. APK кладётся в папку `Builds` рядом с папкой проекта.
- Команды - в `Assets/Scripts/Game/DebugTools/DebugCommands.cs`. Новая команда: метод в этом классе и регистрация в `Start()`:
  ```csharp
  DebugLogConsole.AddCommand("TestCommand", "Test", Test);
  ```

### Запуск
- Шаблон настроен так, что при нажатии **Play** редактор всегда стартует с `BootstrapScene`, независимо от того, какая сцена сейчас открыта. Делает это `Assets/Scripts/Editor/GameInitializer.cs` через `EditorSceneManager.playModeStartScene`.
- При открытии редактора мост **Unity MCP** запускается автоматически. Для подключения в настройках MCP-клиента нужно задать `UNITY_MCP_STATUS_DIR` с абсолютным путём к `.unity-mcp/status` проекта.
