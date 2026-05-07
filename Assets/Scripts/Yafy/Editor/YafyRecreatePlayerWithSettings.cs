#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using System.IO;

namespace Yafy.Editor
{
    public class YafyRecreatePlayerWithSettings : EditorWindow
    {
        private class PlayerSettings
        {
            public Vector2 panelSize;
            public Color panelBgColor;
            public Vector2 albumArtSize;
            public Color albumArtBgColor;
            public int titleFontSize;
            public Color titleColor;
            public FontStyles titleStyle;
            public int artistFontSize;
            public Color artistColor;
            public int timeFontSize;
            public Color timeColor;
            public Vector2 buttonSize;
            public Color buttonColor;
            public int buttonTextSize;
            public Vector2 sliderSize;
            public Color sliderFillColor;
            public Color sliderBgColor;
        }

        [MenuItem("Tools/Yafy/Recreate Player With My Settings")]
        public static void RecreatePlayer()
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

            Transform oldPanel = phoneContainer.Find("PlayerPanel");
            if (oldPanel == null)
            {
                Debug.LogError("PlayerPanel не найден!");
                return;
            }

            PlayerSettings settings = ExtractSettings(oldPanel);

            DestroyImmediate(oldPanel.gameObject);

            GameObject newPanel = CreatePlayerWithSettings(phoneContainer, settings);

            string prefabPath = "Assets/Prefabs/Yafy/PlayerPanel.prefab";
            if (File.Exists(prefabPath))
            {
                AssetDatabase.DeleteAsset(prefabPath);
            }

            PrefabUtility.SaveAsPrefabAsset(newPanel, prefabPath);

            var uiController = canvas.GetComponent<Yafy.UI.YafyUIController>();
            if (uiController != null)
            {
                SerializedObject so = new SerializedObject(uiController);
                so.FindProperty("playerPanel").objectReferenceValue = newPanel;
                so.FindProperty("albumArt").objectReferenceValue = newPanel.transform.Find("TopSection/AlbumArt").GetComponent<RawImage>();
                so.FindProperty("trackTitle").objectReferenceValue = newPanel.transform.Find("TopSection/InfoPanel/TrackTitle").GetComponent<TextMeshProUGUI>();
                so.FindProperty("trackArtist").objectReferenceValue = newPanel.transform.Find("TopSection/InfoPanel/TrackArtist").GetComponent<TextMeshProUGUI>();
                so.FindProperty("progressSlider").objectReferenceValue = newPanel.transform.Find("ControlsPanel/SliderPanel/ProgressSlider").GetComponent<Slider>();
                so.FindProperty("currentTimeText").objectReferenceValue = newPanel.transform.Find("ControlsPanel/SliderPanel/CurrentTime").GetComponent<TextMeshProUGUI>();
                so.FindProperty("durationText").objectReferenceValue = newPanel.transform.Find("ControlsPanel/SliderPanel/Duration").GetComponent<TextMeshProUGUI>();
                so.FindProperty("playPauseButton").objectReferenceValue = newPanel.transform.Find("ControlsPanel/PlayPauseButton").GetComponent<Button>();
                so.FindProperty("playPauseButtonText").objectReferenceValue = newPanel.transform.Find("ControlsPanel/PlayPauseButton/Text").GetComponent<TextMeshProUGUI>();
                so.ApplyModifiedProperties();
            }

            Debug.Log("✅ PlayerPanel пересоздан с твоими настройками!");
            Debug.Log("✅ PlayerPanel неактивен по умолчанию");
            AssetDatabase.Refresh();
            EditorUtility.SetDirty(phoneContainer.gameObject);
        }

        private static PlayerSettings ExtractSettings(Transform oldPanel)
        {
            PlayerSettings settings = new PlayerSettings();

            RectTransform panelRect = oldPanel.GetComponent<RectTransform>();
            settings.panelSize = panelRect.sizeDelta;
            Image panelBg = oldPanel.GetComponent<Image>();
            settings.panelBgColor = panelBg != null ? panelBg.color : new Color(0.12f, 0.12f, 0.15f, 0.95f);

            Transform albumArt = oldPanel.Find("TopSection/AlbumArt");
            if (albumArt != null)
            {
                settings.albumArtSize = albumArt.GetComponent<RectTransform>().sizeDelta;
                RawImage artImg = albumArt.GetComponent<RawImage>();
                settings.albumArtBgColor = artImg != null ? artImg.color : new Color(0.25f, 0.25f, 0.3f, 1f);
            }
            else
            {
                settings.albumArtSize = new Vector2(60, 60);
                settings.albumArtBgColor = new Color(0.25f, 0.25f, 0.3f, 1f);
            }

            Transform title = oldPanel.Find("TopSection/InfoPanel/TrackTitle");
            if (title != null)
            {
                TextMeshProUGUI titleTMP = title.GetComponent<TextMeshProUGUI>();
                settings.titleFontSize = (int)titleTMP.fontSize;
                settings.titleColor = titleTMP.color;
                settings.titleStyle = titleTMP.fontStyle;
            }
            else
            {
                settings.titleFontSize = 16;
                settings.titleColor = Color.white;
                settings.titleStyle = FontStyles.Bold;
            }

            Transform artist = oldPanel.Find("TopSection/InfoPanel/TrackArtist");
            if (artist != null)
            {
                TextMeshProUGUI artistTMP = artist.GetComponent<TextMeshProUGUI>();
                settings.artistFontSize = (int)artistTMP.fontSize;
                settings.artistColor = artistTMP.color;
            }
            else
            {
                settings.artistFontSize = 13;
                settings.artistColor = new Color(0.7f, 0.7f, 0.75f, 1f);
            }

            Transform currentTime = oldPanel.Find("ControlsPanel/SliderPanel/CurrentTime");
            if (currentTime != null)
            {
                TextMeshProUGUI timeTMP = currentTime.GetComponent<TextMeshProUGUI>();
                settings.timeFontSize = (int)timeTMP.fontSize;
                settings.timeColor = timeTMP.color;
            }
            else
            {
                settings.timeFontSize = 11;
                settings.timeColor = new Color(0.6f, 0.6f, 0.65f, 1f);
            }

            Transform button = oldPanel.Find("ControlsPanel/PlayPauseButton");
            if (button != null)
            {
                settings.buttonSize = button.GetComponent<RectTransform>().sizeDelta;
                Image btnImg = button.GetComponent<Image>();
                settings.buttonColor = btnImg != null ? btnImg.color : new Color(0.3f, 0.6f, 1f, 1f);
                Transform btnText = button.Find("Text");
                if (btnText != null)
                {
                    settings.buttonTextSize = (int)btnText.GetComponent<TextMeshProUGUI>().fontSize;
                }
                else
                {
                    settings.buttonTextSize = 26;
                }
            }
            else
            {
                settings.buttonSize = new Vector2(50, 50);
                settings.buttonColor = new Color(0.3f, 0.6f, 1f, 1f);
                settings.buttonTextSize = 26;
            }

            Transform slider = oldPanel.Find("ControlsPanel/SliderPanel/ProgressSlider");
            if (slider != null)
            {
                settings.sliderSize = slider.GetComponent<RectTransform>().sizeDelta;
                Transform fill = slider.Find("Fill Area/Fill");
                if (fill != null)
                {
                    settings.sliderFillColor = fill.GetComponent<Image>().color;
                }
                else
                {
                    settings.sliderFillColor = new Color(0.3f, 0.6f, 1f, 1f);
                }
                Transform bg = slider.Find("Background");
                if (bg != null)
                {
                    settings.sliderBgColor = bg.GetComponent<Image>().color;
                }
                else
                {
                    settings.sliderBgColor = new Color(0.3f, 0.3f, 0.35f, 1f);
                }
            }
            else
            {
                settings.sliderSize = new Vector2(-100, 6);
                settings.sliderFillColor = new Color(0.3f, 0.6f, 1f, 1f);
                settings.sliderBgColor = new Color(0.3f, 0.3f, 0.35f, 1f);
            }

            return settings;
        }

        private static GameObject CreatePlayerWithSettings(Transform parent, PlayerSettings s)
        {
            GameObject panel = new GameObject("PlayerPanel");
            panel.transform.SetParent(parent, false);
            RectTransform panelRect = panel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0, 0);
            panelRect.anchorMax = new Vector2(1, 0);
            panelRect.pivot = new Vector2(0.5f, 0);
            panelRect.anchoredPosition = new Vector2(0, 10);
            panelRect.sizeDelta = s.panelSize;
            Image panelBg = panel.AddComponent<Image>();
            panelBg.color = s.panelBgColor;
            panel.SetActive(false);

            GameObject topSection = new GameObject("TopSection");
            topSection.transform.SetParent(panel.transform, false);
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
            artRect.sizeDelta = new Vector2(s.albumArtSize.x, 0);
            RawImage artImage = albumArt.AddComponent<RawImage>();
            artImage.color = s.albumArtBgColor;

            GameObject infoPanel = new GameObject("InfoPanel");
            infoPanel.transform.SetParent(topSection.transform, false);
            RectTransform infoRect = infoPanel.AddComponent<RectTransform>();
            infoRect.anchorMin = new Vector2(0, 0);
            infoRect.anchorMax = new Vector2(1, 1);
            infoRect.offsetMin = new Vector2(s.albumArtSize.x + 10, 0);
            infoRect.offsetMax = new Vector2(0, 0);

            GameObject titleObj = new GameObject("TrackTitle");
            titleObj.transform.SetParent(infoPanel.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.5f);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.offsetMin = new Vector2(0, 0);
            titleRect.offsetMax = new Vector2(0, -5);
            TextMeshProUGUI title = titleObj.AddComponent<TextMeshProUGUI>();
            title.text = "";
            title.fontSize = s.titleFontSize;
            title.fontStyle = s.titleStyle;
            title.alignment = TextAlignmentOptions.Left;
            title.verticalAlignment = VerticalAlignmentOptions.Middle;
            title.color = s.titleColor;
            title.overflowMode = TextOverflowModes.Ellipsis;

            GameObject artistObj = new GameObject("TrackArtist");
            artistObj.transform.SetParent(infoPanel.transform, false);
            RectTransform artistRect = artistObj.AddComponent<RectTransform>();
            artistRect.anchorMin = new Vector2(0, 0);
            artistRect.anchorMax = new Vector2(1, 0.5f);
            artistRect.offsetMin = new Vector2(0, 5);
            artistRect.offsetMax = new Vector2(0, 0);
            TextMeshProUGUI artist = artistObj.AddComponent<TextMeshProUGUI>();
            artist.text = "";
            artist.fontSize = s.artistFontSize;
            artist.alignment = TextAlignmentOptions.Left;
            artist.verticalAlignment = VerticalAlignmentOptions.Middle;
            artist.color = s.artistColor;
            artist.overflowMode = TextOverflowModes.Ellipsis;

            GameObject bottomSection = new GameObject("ControlsPanel");
            bottomSection.transform.SetParent(panel.transform, false);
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
            btnRect.sizeDelta = s.buttonSize;
            Image btnImage = playButton.AddComponent<Image>();
            btnImage.color = s.buttonColor;
            Button btn = playButton.AddComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.normalColor = s.buttonColor;
            colors.highlightedColor = new Color(s.buttonColor.r * 1.2f, s.buttonColor.g * 1.2f, s.buttonColor.b * 1.2f, s.buttonColor.a);
            colors.pressedColor = new Color(s.buttonColor.r * 0.8f, s.buttonColor.g * 0.8f, s.buttonColor.b * 0.8f, s.buttonColor.a);
            btn.colors = colors;

            GameObject btnText = new GameObject("Text");
            btnText.transform.SetParent(playButton.transform, false);
            RectTransform btnTextRect = btnText.AddComponent<RectTransform>();
            btnTextRect.anchorMin = Vector2.zero;
            btnTextRect.anchorMax = Vector2.one;
            btnTextRect.offsetMin = Vector2.zero;
            btnTextRect.offsetMax = Vector2.zero;
            TextMeshProUGUI btnTMP = btnText.AddComponent<TextMeshProUGUI>();
            btnTMP.text = ">";
            btnTMP.fontSize = s.buttonTextSize;
            btnTMP.alignment = TextAlignmentOptions.Center;
            btnTMP.color = Color.white;

            GameObject sliderPanel = new GameObject("SliderPanel");
            sliderPanel.transform.SetParent(bottomSection.transform, false);
            RectTransform sliderPanelRect = sliderPanel.AddComponent<RectTransform>();
            sliderPanelRect.anchorMin = new Vector2(0, 0);
            sliderPanelRect.anchorMax = new Vector2(1, 1);
            sliderPanelRect.offsetMin = new Vector2(s.buttonSize.x + 10, 0);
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
            currentTMP.fontSize = s.timeFontSize;
            currentTMP.alignment = TextAlignmentOptions.Left;
            currentTMP.color = s.timeColor;

            GameObject slider = new GameObject("ProgressSlider");
            slider.transform.SetParent(sliderPanel.transform, false);
            RectTransform sliderRect = slider.AddComponent<RectTransform>();
            sliderRect.anchorMin = new Vector2(0, 0.5f);
            sliderRect.anchorMax = new Vector2(1, 0.5f);
            sliderRect.pivot = new Vector2(0.5f, 0.5f);
            sliderRect.anchoredPosition = new Vector2(0, 5);
            sliderRect.sizeDelta = s.sliderSize;

            GameObject sliderBg = new GameObject("Background");
            sliderBg.transform.SetParent(slider.transform, false);
            RectTransform bgRect = sliderBg.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            Image bgImage = sliderBg.AddComponent<Image>();
            bgImage.color = s.sliderBgColor;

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
            fillImage.color = s.sliderFillColor;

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
            durationTMP.fontSize = s.timeFontSize;
            durationTMP.alignment = TextAlignmentOptions.Right;
            durationTMP.color = s.timeColor;

            return panel;
        }
    }
}
#endif