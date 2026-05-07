# 🎵 YAFY - Быстрый старт

## ✅ Что уже готово:

- ✅ Все скрипты созданы
- ✅ Система поиска через Deezer API
- ✅ Аудио плеер с fade-in/out
- ✅ Загрузка обложек
- ✅ Кэширование результатов
- ✅ Поддержка кириллицы

## 🚀 Что нужно сделать:

### 1. Создать менеджеры (2 минуты)

**В Unity Editor:**
1. Открой меню `Tools → Yafy → Setup Wizard`
2. Нажми "Create YafyManager in Scene"
3. Нажми "Create EventBus in Scene"

### 2. Настроить UI (10-15 минут)

**Твой Canvas должен содержать:**

```
Canvas
├── SearchPanel
│   ├── InputField (TMP_InputField) - для ввода запроса
│   └── SearchButton (Button) - кнопка поиска
├── ResultsPanel
│   └── ScrollView (ScrollRect)
│       └── Content (Transform) - сюда будут добавляться треки
├── PlayerPanel
│   ├── AlbumArt (RawImage) - обложка
│   ├── TrackTitle (TextMeshProUGUI) - название
│   ├── TrackArtist (TextMeshProUGUI) - артист
│   ├── ProgressSlider (Slider) - прогресс
│   ├── CurrentTime (TextMeshProUGUI) - 00:00
│   ├── Duration (TextMeshProUGUI) - 00:30
│   └── PlayPauseButton (Button)
│       └── ButtonText (TextMeshProUGUI) - "▶" или "⏸"
└── LoadingIndicator (GameObject) - спиннер
```

### 3. Создать префаб TrackItem

**Структура префаба:**
```
TrackItem (GameObject)
├── CoverImage (RawImage) - маленькая обложка
├── TitleText (TextMeshProUGUI) - название трека
├── ArtistText (TextMeshProUGUI) - артист
├── DurationText (TextMeshProUGUI) - длительность
├── PlayButton (Button) - кнопка воспроизведения
└── TrackItemUI (Component) - скрипт управления
```

Сохрани в `Assets/Prefabs/Yafy/TrackItem.prefab`

### 4. Подключить всё вместе

1. Добавь компонент `YafyUIController` на Canvas
2. Перетащи все UI элементы в соответствующие поля Inspector
3. Перетащи префаб TrackItem в поле "Track Item Prefab"

### 5. Готово! 🎉

**Запусти сцену и попробуй:**
- Введи "Кино" в поле поиска
- Нажми кнопку поиска
- Кликни на любой трек
- Наслаждайся музыкой!

## 🎮 Управление

- **Space** - Play/Pause (если добавлен YafyExample)
- **S** - Stop (если добавлен YafyExample)

## 🔧 Настройки

**YafyManager (Inspector):**
- `Debug Mode` - включить логи в Console

**YafyPlayerController:**
- `Fade Duration` - длительность fade-in/out (по умолчанию 0.5 сек)
- `Volume Max` - максимальная громкость (по умолчанию 0.8)

**SpectrumVisualizer (опционально):**
- `Bar Count` - количество полос (рекомендуется 20)
- `Height Multiplier` - высота полос
- `Use Color Gradient` - цветной градиент

## 📝 Примеры поиска

- "Кино - Группа крови"
- "Виктор Цой"
- "Nautilus Pompilius"
- "Би-2"
- "Imagine Dragons"
- "The Beatles"

## 🐛 Если что-то не работает

1. **Проверь Console** - там будут ошибки
2. **Включи Debug Mode** в YafyManager Inspector
3. **Проверь что все поля заполнены** в YafyUIController
4. **Проверь интернет** - API требует подключение
5. **Проверь EventSystem** - должен быть в сцене для UI

## 📚 Документация

Подробная документация в файлах:
- `README.md` - полная документация
- `SETUP_CHECKLIST.md` - детальный чеклист

## 🎨 Кастомизация

После базовой настройки можешь:
- Изменить цвета и шрифты UI
- Добавить анимации
- Настроить позицию логотипа
- Добавить Spectrum Visualizer
- Добавить историю поиска
- Добавить избранное

---

**Время на настройку:** ~15-20 минут
**Сложность:** Легко
**Требования:** Unity 2022.3+, TextMesh Pro, интернет