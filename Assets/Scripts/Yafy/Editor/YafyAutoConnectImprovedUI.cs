#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Yafy.UI;

namespace Yafy.Editor
{
    public class YafyAutoConnectImprovedUI : EditorWindow
    {
        [MenuItem("Tools/Yafy/Connect Improved Player")]
        public static void ConnectImprovedPlayer()
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("Canvas не найден!");
                return;
            }

            YafyUIController uiController = canvas.GetComponent<YafyUIController>();
            if (uiController == null)
            {
                Debug.LogError("YafyUIController не найден на Canvas!");
                return;
            }

            SerializedObject so = new SerializedObject(uiController);

            Transform phoneContainer = canvas.transform.Find("PhoneContainer");
            if (phoneContainer == null)
            {
                Debug.LogError("PhoneContainer не найден!");
                return;
            }

            ConnectSearchPanel(so, phoneContainer);
            ConnectResultsPanel(so, phoneContainer);
            ConnectImprovedPlayerPanel(so, phoneContainer);
            ConnectOther(so, phoneContainer);

            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(uiController);

            Debug.Log("✅ Улучшенный плеер подключен!");
        }

        private static void ConnectSearchPanel(SerializedObject so, Transform parent)
        {
            Transform searchPanel = parent.Find("SearchPanel");
            if (searchPanel != null)
            {
                so.FindProperty("searchPanel").objectReferenceValue = searchPanel.gameObject;
                
                Transform searchField = searchPanel.Find("SearchField");
                if (searchField != null)
                {
                    so.FindProperty("searchField").objectReferenceValue = searchField.GetComponent<TMP_InputField>();
                    Debug.Log("✅ SearchField подключен");
                }

                Transform searchButton = searchPanel.Find("SearchButton");
                if (searchButton != null)
                {
                    so.FindProperty("searchButton").objectReferenceValue = searchButton.GetComponent<Button>();
                    Debug.Log("✅ SearchButton подключен");
                }
            }
        }

        private static void ConnectResultsPanel(SerializedObject so, Transform parent)
        {
            Transform resultsScrollView = parent.Find("ResultsScrollView");
            if (resultsScrollView != null)
            {
                so.FindProperty("resultsScrollView").objectReferenceValue = resultsScrollView.GetComponent<ScrollRect>();
                
                Transform content = resultsScrollView.Find("Viewport/Content");
                if (content != null)
                {
                    so.FindProperty("resultsContent").objectReferenceValue = content;
                    Debug.Log("✅ ResultsContent подключен");
                }
            }
        }

        private static void ConnectImprovedPlayerPanel(SerializedObject so, Transform parent)
        {
            Transform playerPanel = parent.Find("PlayerPanel");
            if (playerPanel == null)
            {
                Debug.LogError("PlayerPanel не найден!");
                return;
            }

            so.FindProperty("playerPanel").objectReferenceValue = playerPanel.gameObject;
            Debug.Log("✅ PlayerPanel подключен");

            Transform albumArt = playerPanel.Find("TopSection/AlbumArt");
            if (albumArt != null)
            {
                so.FindProperty("albumArt").objectReferenceValue = albumArt.GetComponent<RawImage>();
                Debug.Log("✅ AlbumArt подключен");
            }
            else
            {
                Debug.LogWarning("⚠️ AlbumArt не найден по пути TopSection/AlbumArt");
            }

            Transform trackTitle = playerPanel.Find("TopSection/InfoPanel/TrackTitle");
            if (trackTitle != null)
            {
                so.FindProperty("trackTitle").objectReferenceValue = trackTitle.GetComponent<TextMeshProUGUI>();
                Debug.Log("✅ TrackTitle подключен");
            }
            else
            {
                Debug.LogWarning("⚠️ TrackTitle не найден");
            }

            Transform trackArtist = playerPanel.Find("TopSection/InfoPanel/TrackArtist");
            if (trackArtist != null)
            {
                so.FindProperty("trackArtist").objectReferenceValue = trackArtist.GetComponent<TextMeshProUGUI>();
                Debug.Log("✅ TrackArtist подключен");
            }
            else
            {
                Debug.LogWarning("⚠️ TrackArtist не найден");
            }

            Transform progressSlider = playerPanel.Find("ControlsPanel/SliderPanel/ProgressSlider");
            if (progressSlider != null)
            {
                so.FindProperty("progressSlider").objectReferenceValue = progressSlider.GetComponent<Slider>();
                Debug.Log("✅ ProgressSlider подключен");
            }
            else
            {
                Debug.LogWarning("⚠️ ProgressSlider не найден");
            }

            Transform currentTime = playerPanel.Find("ControlsPanel/SliderPanel/CurrentTime");
            if (currentTime != null)
            {
                so.FindProperty("currentTimeText").objectReferenceValue = currentTime.GetComponent<TextMeshProUGUI>();
                Debug.Log("✅ CurrentTime подключен");
            }
            else
            {
                Debug.LogWarning("⚠️ CurrentTime не найден");
            }

            Transform duration = playerPanel.Find("ControlsPanel/SliderPanel/Duration");
            if (duration != null)
            {
                so.FindProperty("durationText").objectReferenceValue = duration.GetComponent<TextMeshProUGUI>();
                Debug.Log("✅ Duration подключен");
            }
            else
            {
                Debug.LogWarning("⚠️ Duration не найден");
            }

            Transform playPauseButton = playerPanel.Find("ControlsPanel/PlayPauseButton");
            if (playPauseButton != null)
            {
                so.FindProperty("playPauseButton").objectReferenceValue = playPauseButton.GetComponent<Button>();
                Debug.Log("✅ PlayPauseButton подключен");

                Transform buttonText = playPauseButton.Find("Text");
                if (buttonText != null)
                {
                    so.FindProperty("playPauseButtonText").objectReferenceValue = buttonText.GetComponent<TextMeshProUGUI>();
                    Debug.Log("✅ PlayPauseButtonText подключен");
                }
            }
            else
            {
                Debug.LogWarning("⚠️ PlayPauseButton не найден");
            }
        }

        private static void ConnectOther(SerializedObject so, Transform parent)
        {
            Transform loadingIndicator = parent.Find("LoadingIndicator");
            if (loadingIndicator != null)
            {
                so.FindProperty("loadingIndicator").objectReferenceValue = loadingIndicator.gameObject;
                Debug.Log("✅ LoadingIndicator подключен");
            }

            string prefabPath = "Assets/Prefabs/Yafy/TrackItem.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab != null)
            {
                so.FindProperty("trackItemPrefab").objectReferenceValue = prefab;
                Debug.Log("✅ TrackItem prefab подключен");
            }
        }
    }
}
#endif