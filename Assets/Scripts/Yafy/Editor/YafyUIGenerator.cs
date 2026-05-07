#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Yafy.UI;

namespace Yafy.Editor
{
    public class YafyUIGenerator : EditorWindow
    {
        [MenuItem("Tools/Yafy/Generate UI")]
        public static void ShowWindow()
        {
            GetWindow<YafyUIGenerator>("Yafy UI Generator");
        }

        private void OnGUI()
        {
            GUILayout.Label("Yafy UI Generator", EditorStyles.boldLabel);
            GUILayout.Space(10);

            GUILayout.Label("Это создаст всю UI структуру на вашем Canvas", EditorStyles.wordWrappedLabel);
            GUILayout.Space(10);

            if (GUILayout.Button("Создать UI на Canvas", GUILayout.Height(40)))
            {
                GenerateUI();
            }

            GUILayout.Space(20);
            GUILayout.Label("После создания:", EditorStyles.boldLabel);
            GUILayout.Label("1. Настрой позиции элементов");
            GUILayout.Label("2. Измени цвета и шрифты");
            GUILayout.Label("3. Создай префаб TrackItem");
            GUILayout.Label("4. Подключи всё в YafyUIController");
        }

        private void GenerateUI()
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("Canvas не найден! Создайте Canvas сначала.");
                return;
            }

            YafyUIController uiController = canvas.GetComponent<YafyUIController>();
            if (uiController == null)
            {
                uiController = canvas.gameObject.AddComponent<YafyUIController>();
            }

            GameObject searchPanel = CreateSearchPanel(canvas.transform);
            GameObject resultsPanel = CreateResultsPanel(canvas.transform);
            GameObject playerPanel = CreatePlayerPanel(canvas.transform);
            GameObject loadingIndicator = CreateLoadingIndicator(canvas.transform);

            Debug.Log("✅ UI создан успешно! Настрой позиции в Inspector.");
            Selection.activeGameObject = canvas.gameObject;
        }

        private GameObject CreateSearchPanel(Transform parent)
        {
            GameObject panel = new GameObject("SearchPanel");
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(0.5f, 1);
            rect.anchoredPosition = new Vector2(0, -20);
            rect.sizeDelta = new Vector2(-40, 60);

            GameObject inputField = new GameObject("SearchField");
            inputField.transform.SetParent(panel.transform, false);
            RectTransform inputRect = inputField.AddComponent<RectTransform>();
            inputRect.anchorMin = new Vector2(0, 0);
            inputRect.anchorMax = new Vector2(1, 1);
            inputRect.offsetMin = new Vector2(0, 0);
            inputRect.offsetMax = new Vector2(-80, 0);

            Image inputBg = inputField.AddComponent<Image>();
            inputBg.color = new Color(0.9f, 0.9f, 0.9f, 1f);

            TMP_InputField input = inputField.AddComponent<TMP_InputField>();
            input.textComponent = CreateText(inputField.transform, "Text", "Поиск музыки...", 16, TextAlignmentOptions.Left);
            input.placeholder = CreateText(inputField.transform, "Placeholder", "Введите название...", 16, TextAlignmentOptions.Left);
            ((TextMeshProUGUI)input.placeholder).color = new Color(0.5f, 0.5f, 0.5f, 1f);

            GameObject button = new GameObject("SearchButton");
            button.transform.SetParent(panel.transform, false);
            RectTransform btnRect = button.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(1, 0);
            btnRect.anchorMax = new Vector2(1, 1);
            btnRect.pivot = new Vector2(1, 0.5f);
            btnRect.anchoredPosition = Vector2.zero;
            btnRect.sizeDelta = new Vector2(70, 0);

            Image btnImage = button.AddComponent<Image>();
            btnImage.color = new Color(0.2f, 0.6f, 1f, 1f);
            button.AddComponent<Button>();

            TextMeshProUGUI btnText = CreateText(button.transform, "Text", "⌕", 28, TextAlignmentOptions.Center);
            btnText.color = Color.white;

            return panel;
        }

        private GameObject CreateResultsPanel(Transform parent)
        {
            GameObject scrollView = new GameObject("ResultsScrollView");
            scrollView.transform.SetParent(parent, false);
            RectTransform rect = scrollView.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 1);
            rect.offsetMin = new Vector2(20, 120);
            rect.offsetMax = new Vector2(-20, -100);

            Image bg = scrollView.AddComponent<Image>();
            bg.color = new Color(1f, 1f, 1f, 0.1f);

            ScrollRect scroll = scrollView.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;

            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollView.transform, false);
            RectTransform vpRect = viewport.AddComponent<RectTransform>();
            vpRect.anchorMin = Vector2.zero;
            vpRect.anchorMax = Vector2.one;
            vpRect.offsetMin = Vector2.zero;
            vpRect.offsetMax = Vector2.zero;
            viewport.AddComponent<Image>();
            viewport.AddComponent<Mask>().showMaskGraphic = false;

            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewport.transform, false);
            RectTransform contentRect = content.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.anchoredPosition = Vector2.zero;
            contentRect.sizeDelta = new Vector2(0, 500);

            VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 10;
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.childControlHeight = false;
            layout.childControlWidth = true;
            layout.childForceExpandHeight = false;
            layout.childForceExpandWidth = true;
            layout.childAlignment = TextAnchor.UpperCenter;

            ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = vpRect;
            scroll.content = contentRect;

            return scrollView;
        }

        private GameObject CreatePlayerPanel(Transform parent)
        {
            GameObject panel = new GameObject("PlayerPanel");
            panel.transform.SetParent(parent, false);
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 0);
            rect.pivot = new Vector2(0.5f, 0);
            rect.anchoredPosition = new Vector2(0, 20);
            rect.sizeDelta = new Vector2(-40, 100);

            Image bg = panel.AddComponent<Image>();
            bg.color = new Color(0.1f, 0.1f, 0.1f, 0.9f);

            GameObject albumArt = new GameObject("AlbumArt");
            albumArt.transform.SetParent(panel.transform, false);
            RectTransform artRect = albumArt.AddComponent<RectTransform>();
            artRect.anchorMin = new Vector2(0, 0);
            artRect.anchorMax = new Vector2(0, 1);
            artRect.pivot = new Vector2(0, 0.5f);
            artRect.anchoredPosition = new Vector2(10, 0);
            artRect.sizeDelta = new Vector2(80, -20);
            albumArt.AddComponent<RawImage>();

            GameObject infoPanel = new GameObject("InfoPanel");
            infoPanel.transform.SetParent(panel.transform, false);
            RectTransform infoRect = infoPanel.AddComponent<RectTransform>();
            infoRect.anchorMin = new Vector2(0, 0.5f);
            infoRect.anchorMax = new Vector2(1, 1);
            infoRect.offsetMin = new Vector2(100, 0);
            infoRect.offsetMax = new Vector2(-10, -10);

            TextMeshProUGUI title = CreateText(infoPanel.transform, "TrackTitle", "Название трека", 14, TextAlignmentOptions.Left);
            title.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -5);
            title.color = Color.white;
            title.fontStyle = FontStyles.Bold;

            TextMeshProUGUI artist = CreateText(infoPanel.transform, "TrackArtist", "Артист", 12, TextAlignmentOptions.Left);
            artist.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -25);
            artist.color = new Color(0.8f, 0.8f, 0.8f, 1f);

            GameObject controlsPanel = new GameObject("ControlsPanel");
            controlsPanel.transform.SetParent(panel.transform, false);
            RectTransform controlsRect = controlsPanel.AddComponent<RectTransform>();
            controlsRect.anchorMin = new Vector2(0, 0);
            controlsRect.anchorMax = new Vector2(1, 0.5f);
            controlsRect.offsetMin = new Vector2(100, 10);
            controlsRect.offsetMax = new Vector2(-10, 0);

            GameObject slider = new GameObject("ProgressSlider");
            slider.transform.SetParent(controlsPanel.transform, false);
            RectTransform sliderRect = slider.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0, 0.5f);
            sliderRect.anchorMax = new Vector2(1, 0.5f);
            sliderRect.pivot = new Vector2(0.5f, 0.5f);
            sliderRect.anchoredPosition = Vector2.zero;
            sliderRect.sizeDelta = new Vector2(-120, 20);

            Slider sliderComp = slider.AddComponent<Slider>();
            sliderComp.minValue = 0;
            sliderComp.maxValue = 1;

            GameObject sliderBg = new GameObject("Background");
            sliderBg.transform.SetParent(slider.transform, false);
            RectTransform bgRect = sliderBg.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            Image bgImage = sliderBg.AddComponent<Image>();
            bgImage.color = new Color(0.3f, 0.3f, 0.3f, 1f);

            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(slider.transform, false);
            RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
            fillAreaRect.anchorMin = Vector2.zero;
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.offsetMin = Vector2.zero;
            fillAreaRect.offsetMax = Vector2.zero;

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            RectTransform fillRect = fill.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            Image fillImage = fill.AddComponent<Image>();
            fillImage.color = new Color(0.2f, 0.6f, 1f, 1f);

            sliderComp.fillRect = fillRect;

            GameObject playButton = new GameObject("PlayPauseButton");
            playButton.transform.SetParent(controlsPanel.transform, false);
            RectTransform btnRect = playButton.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(1, 0.5f);
            btnRect.anchorMax = new Vector2(1, 0.5f);
            btnRect.pivot = new Vector2(1, 0.5f);
            btnRect.anchoredPosition = Vector2.zero;
            btnRect.sizeDelta = new Vector2(40, 40);

            Image btnImage = playButton.AddComponent<Image>();
            btnImage.color = new Color(0.2f, 0.6f, 1f, 1f);
            playButton.AddComponent<Button>();

            TextMeshProUGUI btnText = CreateText(playButton.transform, "PlayPauseButtonText", "▶", 20, TextAlignmentOptions.Center);
            btnText.color = Color.white;

            TextMeshProUGUI currentTime = CreateText(controlsPanel.transform, "CurrentTime", "00:00", 10, TextAlignmentOptions.Left);
            currentTime.GetComponent<RectTransform>().anchorMin = new Vector2(0, 0.5f);
            currentTime.GetComponent<RectTransform>().anchorMax = new Vector2(0, 0.5f);
            currentTime.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -15);
            currentTime.color = new Color(0.7f, 0.7f, 0.7f, 1f);

            TextMeshProUGUI duration = CreateText(controlsPanel.transform, "Duration", "00:30", 10, TextAlignmentOptions.Right);
            duration.GetComponent<RectTransform>().anchorMin = new Vector2(1, 0.5f);
            duration.GetComponent<RectTransform>().anchorMax = new Vector2(1, 0.5f);
            duration.GetComponent<RectTransform>().anchoredPosition = new Vector2(-50, -15);
            duration.color = new Color(0.7f, 0.7f, 0.7f, 1f);

            panel.SetActive(false);

            return panel;
        }

        private GameObject CreateLoadingIndicator(Transform parent)
        {
            GameObject loading = new GameObject("LoadingIndicator");
            loading.transform.SetParent(parent, false);
            RectTransform rect = loading.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(100, 100);

            TextMeshProUGUI text = CreateText(loading.transform, "Text", "⏳ Загрузка...", 18, TextAlignmentOptions.Center);
            text.color = Color.white;

            loading.SetActive(false);

            return loading;
        }

        private TextMeshProUGUI CreateText(Transform parent, string name, string text, int fontSize, TextAlignmentOptions alignment)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            RectTransform rect = textObj.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = Color.black;

            return tmp;
        }
    }
}
#endif