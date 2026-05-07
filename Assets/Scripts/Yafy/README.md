# 🎵 YAFY - Music Player for Unity

## 📦 Установка завершена!

Все скрипты созданы. Теперь нужно настроить UI.

## 🚀 Быстрый старт

### 1. Создать менеджеры в сцене

**Вариант A: Через меню**
- `Tools → Yafy → Setup Wizard`
- Нажми "Create YafyManager in Scene"
- Нажми "Create EventBus in Scene"

**Вариант B: Вручную**
- Создай пустой GameObject с именем "YafyManager"
- Добавь компонент `YafyManager`
- Создай пустой GameObject с именем "YafyEventBus"
- Добавь компонент `YafyEventBus`

### 2. Настроить UI

Твой Canvas должен содержать:

#### Поисковая панель:
- `TMP_InputField` для ввода запроса
- `Button` для поиска

#### Панель результатов:
- `ScrollView` с `Scroll Rect`
- `Content` (Transform для элементов)

#### Панель плеера:
- `RawImage` для обложки альбома
- `TextMeshProUGUI` для названия трека
- `TextMeshProUGUI` для артиста
- `Slider` для прогресса
- `TextMeshProUGUI` для текущего времени
- `TextMeshProUGUI` для длительности
- `Button` для Play/Pause

#### Префаб TrackItem должен содержать:
- `TextMeshProUGUI` для названия
- `TextMeshProUGUI` для артиста
- `TextMeshProUGUI` для длительности
- `RawImage` для обложки
- `Button` для воспроизведения
- Компонент `TrackItemUI`

### 3. Подключить UI Controller

- Добавь компонент `YafyUIController` на твой Canvas
- Перетащи все UI элементы в соответствующие поля в Inspector

### 4. Готово!

Теперь можно:
- Искать треки через Deezer API
- Воспроизводить 30-секундные превью
- Видеть обложки альбомов
- Управлять воспроизведением

## 📁 Структура проекта

```
Assets/Scripts/Yafy/
├── Core/
│   ├── YafyManager.cs          (Главный менеджер - Singleton)
│   ├── YafyEventBus.cs         (Система событий)
│   └── YafyEnums.cs            (Перечисления)
├── Data/
│   ├── Track.cs                (Модель трека)
│   ├── DeezerModels.cs         (Модели Deezer API)
│   └── SearchCache.cs          (Кэш результатов)
├── Controllers/
│   ├── YafyNetworkManager.cs   (Сетевые запросы)
│   ├── YafyPlayerController.cs (Аудио плеер)
│   └── YafySearchController.cs (Логика поиска)
├── UI/
│   ├── YafyUIController.cs     (Главный UI контроллер)
│   └── TrackItemUI.cs          (UI элемент трека)
├── Utils/
│   ├── CoverManager.cs         (Загрузка обложек)
│   └── SpectrumVisualizer.cs   (Визуализация спектра)
└── Editor/
    └── YafySetupWizard.cs      (Мастер настройки)
```

## 🎨 Особенности

✅ **Deezer API** - бесплатный поиск треков
✅ **Кэширование** - результаты поиска и обложки
✅ **Fade In/Out** - плавное воспроизведение
✅ **Event-Driven** - слабая связанность компонентов
✅ **Spectrum Visualizer** - визуализация аудио
✅ **Кириллица** - поддержка русских запросов

## 🔧 API

### Поиск треков
```csharp
YafyManager.Instance.SearchController.Search("Кино - Группа крови");
```

### Воспроизведение
```csharp
YafyManager.Instance.PlayerController.PlayTrack(track);
YafyManager.Instance.PlayerController.Pause();
YafyManager.Instance.PlayerController.Resume();
YafyManager.Instance.PlayerController.Stop();
```

### События
```csharp
YafyEventBus.Instance.OnSearchComplete.AddListener((tracks) => {
    Debug.Log($"Found {tracks.Count} tracks");
});

YafyEventBus.Instance.OnTrackSelected.AddListener((track) => {
    Debug.Log($"Playing: {track.title}");
});
```

## 🐛 Отладка

- Включи `Debug Mode` в YafyManager Inspector
- Смотри логи в Console
- Проверь что все UI элементы назначены в YafyUIController

## 📝 TODO (опционально)

- [ ] История поиска (PlayerPrefs)
- [ ] Избранное
- [ ] Плейлисты
- [ ] Локализация (EN/RU)
- [ ] Haptic Feedback

---

**Создано:** 2026-05-04
**Unity версия:** 2022.3 LTS
**API:** Deezer Public API