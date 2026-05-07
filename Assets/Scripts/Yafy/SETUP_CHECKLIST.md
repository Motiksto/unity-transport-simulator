# ✅ Yafy Setup Checklist

## Phase 1: Backend (Готово ✅)

- [x] YafyManager (Singleton)
- [x] YafyEventBus (Events)
- [x] YafyEnums (PlayState, MusicSource, UIState)
- [x] Track Model
- [x] Deezer API Models
- [x] SearchCache
- [x] YafyNetworkManager (API запросы)
- [x] YafyPlayerController (Аудио плеер)
- [x] YafySearchController (Поиск)
- [x] CoverManager (Загрузка обложек)
- [x] SpectrumVisualizer (Визуализация)

## Phase 2: UI Setup (Нужно сделать)

### Шаг 1: Создать менеджеры в сцене

1. Открой Unity Editor
2. Перейди в меню `Tools → Yafy → Setup Wizard`
3. Нажми "Create YafyManager in Scene"
4. Нажми "Create EventBus in Scene"

### Шаг 2: Настроить Canvas

1. Найди свой Canvas в сцене
2. Добавь компонент `YafyUIController`

### Шаг 3: Создать UI элементы

Тебе нужно создать (или уже есть):

#### Поисковая панель:
- [ ] `TMP_InputField` - поле ввода для поиска
- [ ] `Button` - кнопка поиска
- [ ] `GameObject` - панель поиска (родитель)

#### Результаты поиска:
- [ ] `ScrollRect` - прокручиваемая область
- [ ] `Transform` - Content (контейнер для результатов)
- [ ] `GameObject` - префаб TrackItem

#### Плеер:
- [ ] `GameObject` - панель плеера
- [ ] `RawImage` - обложка альбома
- [ ] `TextMeshProUGUI` - название трека
- [ ] `TextMeshProUGUI` - артист
- [ ] `Slider` - прогресс воспроизведения
- [ ] `TextMeshProUGUI` - текущее время
- [ ] `TextMeshProUGUI` - длительность
- [ ] `Button` - Play/Pause
- [ ] `TextMeshProUGUI` - текст на кнопке Play/Pause

#### Дополнительно:
- [ ] `GameObject` - индикатор загрузки (спиннер)
- [ ] `RawImage` - логотип Yafy

### Шаг 4: Создать префаб TrackItem

1. Создай пустой GameObject
2. Добавь компоненты:
   - [ ] `TextMeshProUGUI` - название трека
   - [ ] `TextMeshProUGUI` - артист
   - [ ] `TextMeshProUGUI` - длительность
   - [ ] `RawImage` - обложка
   - [ ] `Button` - кнопка воспроизведения
   - [ ] `TrackItemUI` - скрипт управления
3. Сохрани как префаб в `Assets/Prefabs/Yafy/`

### Шаг 5: Подключить UI к контроллеру

1. Выбери Canvas с компонентом `YafyUIController`
2. В Inspector перетащи все созданные UI элементы в соответствующие поля:
   - Search Panel → searchPanel
   - Search Field → searchField
   - Search Button → searchButton
   - Results ScrollView → resultsScrollView
   - Results Content → resultsContent
   - Track Item Prefab → trackItemPrefab
   - Player Panel → playerPanel
   - Album Art → albumArt
   - Track Title → trackTitle
   - Track Artist → trackArtist
   - Progress Slider → progressSlider
   - Current Time → currentTimeText
   - Duration → durationText
   - Play/Pause Button → playPauseButton
   - Play/Pause Text → playPauseButtonText
   - Loading Indicator → loadingIndicator
   - Logo → logoImage

### Шаг 6: Настроить префаб TrackItem

1. Открой префаб TrackItem
2. Выбери компонент `TrackItemUI`
3. Перетащи элементы:
   - Title Text → titleText
   - Artist Text → artistText
   - Duration Text → durationText
   - Cover Image → coverImage
   - Play Button → playButton

## Phase 3: Тестирование

### Базовые тесты:

1. [ ] Запусти сцену
2. [ ] Введи запрос в поле поиска (например: "Кино")
3. [ ] Нажми кнопку поиска
4. [ ] Проверь что появились результаты
5. [ ] Кликни на трек
6. [ ] Проверь что начало воспроизведение
7. [ ] Проверь что отображается обложка
8. [ ] Проверь что работает прогресс-бар
9. [ ] Проверь кнопку Play/Pause

### Проверка кириллицы:

- [ ] Поиск: "Кино - Группа крови"
- [ ] Поиск: "Виктор Цой"
- [ ] Поиск: "Nautilus Pompilius"

### Проверка ошибок:

- [ ] Поиск с пустым запросом
- [ ] Поиск несуществующего трека
- [ ] Отключи интернет и попробуй поиск

## Phase 4: Оптимизация (опционально)

- [ ] Добавить анимации UI
- [ ] Настроить цвета и шрифты
- [ ] Добавить Spectrum Visualizer
- [ ] Настроить позицию логотипа
- [ ] Добавить историю поиска
- [ ] Добавить избранное

## 🐛 Troubleshooting

### Проблема: Не находит треки
- Проверь интернет соединение
- Проверь Console на ошибки
- Включи Debug Mode в YafyManager

### Проблема: Не воспроизводится аудио
- Проверь что AudioSource добавлен на YafyManager
- Проверь что preview URL не пустой
- Проверь Console на ошибки загрузки

### Проблема: Не отображаются обложки
- Проверь что RawImage компоненты назначены
- Проверь что coverUrl не пустой
- Проверь Console на ошибки загрузки

### Проблема: UI не реагирует
- Проверь что все поля в YafyUIController заполнены
- Проверь что YafyManager и YafyEventBus есть в сцене
- Проверь что Canvas имеет EventSystem

## 📞 Поддержка

Если что-то не работает:
1. Проверь Console на ошибки
2. Включи Debug Mode в YafyManager Inspector
3. Проверь что все компоненты на месте
4. Перечитай README.md

---

**Дата создания:** 2026-05-04
**Статус:** Backend готов, UI нужно настроить