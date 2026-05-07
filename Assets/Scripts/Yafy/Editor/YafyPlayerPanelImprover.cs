#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;

namespace Yafy.Editor
{
    public class YafyPlayerPanelImprover : EditorWindow
    {
        [MenuItem("Tools/Yafy/Improve Player Panel")]
        public static void ImprovePlayerPanel()
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("Canvas не найден!");
                return;
            }

            Transform phoneContainer = canvas.transform.Find("PhoneContainer");
            if (phoneContainer == null)
            {
                Debug.LogError("PhoneContainer не найден!");
                return;
            }

            Transform playerPanel = phoneContainer.Find("PlayerPanel");
            if (playerPanel == null)
            {
                Debug.LogError("PlayerPanel не найден!");
                return;
            }

            foreach (Transform child in playerPanel)
            {
                DestroyImmediate(child.gameObject);
            }

            RectTransform panelRect = playerPanel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0, 0);
            panelRect.anchorMax = new Vector2(1, 0);
            panelRect.pivot = new Vector2(0.5f, 0);
            panelRect.anchoredPosition = new Vector2(0, 10);
            panelRect.sizeDelta = new Vector2(-20, 140);

            Image bg = playerPanel.GetComponent<Image>();
            if (bg == null) bg = playerPanel.gameObject.AddComponent<Image>();
            bg.color = new Color(0.12f, 0.12f, 0.15f, 0.95f);

            CreateImprovedPlayerLayout(playerPanel);

            Debug.Log("✅ Player Panel улучшен!");
            EditorUtility.SetDirty(playerPanel.gameObject);
        }

        private static void CreateImprovedPlayerLayout(Transform parent)
        {
            GameObject topSection = new GameObject("TopSection");
            topSection.transform.SetParent(parent, false);
            RectTransform topRect = topSection.AddComponent<RectTransform>();
            topRect.anchorMin = new Vector2(0, 0.5f);
            topRect.anchorMax = new Vector2(1, 1);
            topRect.offsetMin = new Vector2(10, 0);
            topRect.offsetMax = new Vector2(-10, -10);

            GameObject albumArt = new GameObject("AlbumArt");
            albumArt.transform.SetParent(topSection.transform, false);
            RectTransform artRect = albumArt.AddComponent<RectTransform>();
            artRect.anchorMin = new Vector2(0, 0);
            artRect.anchorMax = new Vector2(0, 1);
            artRect.pivot = new Vector2(0, 0.5f);
            artRect.anchoredPosition = Vector2.zero;
            artRect.sizeDelta = new Vector2(60, 0);
            RawImage artImage = albumArt.AddComponent<RawImage>();
            artImage.color = new Color(0.25f, 0.25f, 0.3f, 1f);

            GameObject infoPanel = new GameObject("InfoPanel");
            infoPanel.transform.SetParent(topSection.transform, false);
            RectTransform infoRect = infoPanel.AddComponent<RectTransform>();
            infoRect.anchorMin = new Vector2(0, 0);
            infoRect.anchorMax = new Vector2(1, 1);
            infoRect.offsetMin = new Vector2(70, 0);
            infoRect.offsetMax = new Vector2(0, 0);

            GameObject titleObj = new GameObject("TrackTitle");
            titleObj.transform.SetParent(infoPanel.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.5f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.offsetMin = new Vector2(0, 0);
            titleRect.offsetMax = new Vector2(0, -5);
            TextMeshProUGUI title = titleObj.AddComponent<TextMeshProUGUI>();
            title.text = "Название трека";
            title.fontSize = 16;
            title.fontStyle = FontStyles.Bold;
            title.alignment = TextAlignmentOptions.Left;
            title.verticalAlignment = VerticalAlignmentOptions.Middle;
            title.color = Color.white;
            title.overflowMode = TextOverflowModes.Ellipsis;

            GameObject artistObj = new GameObject("TrackArtist");
            artistObj.transform.SetParent(infoPanel.transform, false);
            RectTransform artistRect = artistObj.AddComponent<RectTransform>();
            artistRect.anchorMin = new Vector2(0, 0);
            artistRect.anchorMax = new Vector2(1, 0.5f);
            artistRect.offsetMin = new Vector2(0, 5);
            artistRect.offsetMax = new Vector2(0, 0);
            TextMeshProUGUI artist = artistObj.AddComponent<TextMeshProUGUI>();
            artist.text = "Артист";
            artist.fontSize = 13;
            artist.alignment = TextAlignmentOptions.Left;
            artist.verticalAlignment = VerticalAlignmentOptions.Middle;
            artist.color = new Color(0.7f, 0.7f, 0.75f, 1f);
            artist.overflowMode = TextOverflowModes.Ellipsis;

            GameObject bottomSection = new GameObject("ControlsPanel");
            bottomSection.transform.SetParent(parent, false);
            RectTransform bottomRect = bottomSection.AddComponent<RectTransform>();
            bottomRect.anchorMin = new Vector2(0, 0);
            bottomRect.anchorMax = new Vector2(1, 0.5f);
            bottomRect.offsetMin = new Vector2(10, 10);
            bottomRect.offsetMax = new Vector2(-10, 0);

            GameObject playButton = new GameObject("PlayPauseButton");
            playButton.transform.SetParent(bottomSection.transform, false);
            RectTransform btnRect = playButton.AddComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(0, 0.5f);
            btnRect.anchorMax = new Vector2(0, 0.5f);
            btnRect.pivot = new Vector2(0, 0.5f);
            btnRect.anchoredPosition = Vector2.zero;
            btnRect.sizeDelta = new Vector2(50, 50);
            Image btnImage = playButton.AddComponent<Image>();
            btnImage.color = new Color(0.3f, 0.6f, 1f, 1f);
            Button btn = playButton.AddComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.normalColor = new Color(0.3f, 0.6f, 1f, 1f);
            colors.highlightedColor = new Color(0.4f, 0.7f, 1f, 1f);
            colors.pressedColor = new Color(0.2f, 0.5f, 0.9f, 1f);
            btn.colors = colors;

            GameObject btnText = new GameObject("Text");
            btnText.transform.SetParent(playButton.transform, false);
            RectTransform btnTextRect = btnText.AddComponent<RectTransform>();
            btnTextRect.anchorMin = Vector2.zero;
            btnTextRect.anchorMax = Vector2.one;
            btnTextRect.offsetMin = Vector2.zero;
            btnTextRect.offsetMax = Vector2.zero;
            TextMeshProUGUI btnTMP = btnText.AddComponent<TextMeshProUGUI>();
            btnTMP.text = "▶";
            btnTMP.fontSize = 26;
            btnTMP.alignment = TextAlignmentOptions.Center;
            btnTMP.color = Color.white;

            GameObject sliderPanel = new GameObject("SliderPanel");
            sliderPanel.transform.SetParent(bottomSection.transform, false);
            RectTransform sliderPanelRect = sliderPanel.AddComponent<RectTransform>();
            sliderPanelRect.anchorMin = new Vector2(0, 0);
            sliderPanelRect.anchorMax = new Vector2(1, 1);
            sliderPanelRect.offsetMin = new Vector2(60, 0);
            sliderPanelRect.offsetMax = new Vector2(0, 0);

            GameObject currentTime = new GameObject("CurrentTime");
            currentTime.transform.SetParent(sliderPanel.transform, false);
            RectTransform currentRect = currentTime.AddComponent<RectTransform>();
            currentRect.anchorMin = new Vector2(0, 0);
            currentRect.anchorMax = new Vector2(0, 0);
            currentRect.pivot = new Vector2(0, 0);
            currentRect.anchoredPosition = new Vector2(0, 0);
            currentRect.sizeDelta = new Vector2(45, 20);
            TextMeshProUGUI currentTMP = currentTime.AddComponent<TextMeshProUGUI>();
            currentTMP.text = "0:00";
            currentTMP.fontSize = 11;
            currentTMP.alignment = TextAlignmentOptions.Left;
            currentTMP.color = new Color(0.6f, 0.6f, 0.65f, 1f);

            GameObject slider = new GameObject("ProgressSlider");
            slider.transform.SetParent(sliderPanel.transform, false);
            RectTransform sliderRect = slider.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0, 0.5f);
            sliderRect.anchorMax = new Vector2(1, 0.5f);
            sliderRect.pivot = new Vector2(0.5f, 0.5f);
            sliderRect.anchoredPosition = new Vector2(0, 5);
            sliderRect.sizeDelta = new Vector2(-100, 6);

            GameObject sliderBg = new GameObject("Background");
            sliderBg.transform.SetParent(slider.transform, false);
            RectTransform bgRect = sliderBg.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            Image bgImage = sliderBg.AddComponent<Image>();
            bgImage.color = new Color(0.3f, 0.3f, 0.35f, 1f);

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
            fillImage.color = new Color(0.3f, 0.6f, 1f, 1f);

            Slider sliderComp = slider.AddComponent<Slider>();
            sliderComp.fillRect = fillRect;
            sliderComp.minValue = 0;
            sliderComp.maxValue = 1;

            GameObject duration = new GameObject("Duration");
            duration.transform.SetParent(sliderPanel.transform, false);
            RectTransform durationRect = duration.AddComponent<RectTransform>();
            durationRect.anchorMin = new Vector2(1, 0);
            durationRect.anchorMax = new Vector2(1, 0);
            durationRect.pivot = new Vector2(1, 0);
            durationRect.anchoredPosition = new Vector2(0, 0);
            durationRect.sizeDelta = new Vector2(45, 20);
            TextMeshProUGUI durationTMP = duration.AddComponent<TextMeshProUGUI>();
            durationTMP.text = "0:30";
            durationTMP.fontSize = 11;
            durationTMP.alignment = TextAlignmentOptions.Right;
            durationTMP.color = new Color(0.6f, 0.6f, 0.65f, 1f);
        }
    }
}
#endif