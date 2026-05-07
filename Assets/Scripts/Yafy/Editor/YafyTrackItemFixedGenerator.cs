#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Yafy.UI;
using System.IO;

namespace Yafy.Editor
{
    public class YafyTrackItemFixedGenerator : EditorWindow
    {
        [MenuItem("Tools/Yafy/Recreate TrackItem Prefab")]
        public static void RecreateTrackItemPrefab()
        {
            string prefabPath = "Assets/Prefabs/Yafy/TrackItem.prefab";
            
            if (File.Exists(prefabPath))
            {
                AssetDatabase.DeleteAsset(prefabPath);
            }

            GameObject trackItem = new GameObject("TrackItem");
            RectTransform rect = trackItem.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(0, 90);

            Image bg = trackItem.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.25f, 1f);

            Button button = trackItem.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.2f, 0.2f, 0.25f, 1f);
            colors.highlightedColor = new Color(0.25f, 0.25f, 0.3f, 1f);
            colors.pressedColor = new Color(0.15f, 0.15f, 0.2f, 1f);
            button.colors = colors;

            GameObject cover = new GameObject("CoverImage");
            cover.transform.SetParent(trackItem.transform, false);
            RectTransform coverRect = cover.AddComponent<RectTransform>();
            coverRect.anchorMin = new Vector2(0, 0.5f);
            coverRect.anchorMax = new Vector2(0, 0.5f);
            coverRect.pivot = new Vector2(0, 0.5f);
            coverRect.anchoredPosition = new Vector2(10, 0);
            coverRect.sizeDelta = new Vector2(70, 70);
            RawImage coverImage = cover.AddComponent<RawImage>();
            coverImage.color = new Color(0.3f, 0.3f, 0.35f, 1f);

            GameObject infoPanel = new GameObject("InfoPanel");
            infoPanel.transform.SetParent(trackItem.transform, false);
            RectTransform infoRect = infoPanel.AddComponent<RectTransform>();
            infoRect.anchorMin = new Vector2(0, 0);
            infoRect.anchorMax = new Vector2(1, 1);
            infoRect.offsetMin = new Vector2(90, 10);
            infoRect.offsetMax = new Vector2(-70, -10);

            GameObject titleObj = new GameObject("TitleText");
            titleObj.transform.SetParent(infoPanel.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 1);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.pivot = new Vector2(0, 1);
            titleRect.anchoredPosition = new Vector2(0, -5);
            titleRect.sizeDelta = new Vector2(0, 30);
            TextMeshProUGUI title = titleObj.AddComponent<TextMeshProUGUI>();
            title.text = "Track Title";
            title.fontSize = 16;
            title.fontStyle = FontStyles.Bold;
            title.alignment = TextAlignmentOptions.Left;
            title.color = Color.white;
            title.overflowMode = TextOverflowModes.Ellipsis;

            GameObject artistObj = new GameObject("ArtistText");
            artistObj.transform.SetParent(infoPanel.transform, false);
            RectTransform artistRect = artistObj.AddComponent<RectTransform>();
            artistRect.anchorMin = new Vector2(0, 1);
            artistRect.anchorMax = new Vector2(1, 1);
            artistRect.pivot = new Vector2(0, 1);
            artistRect.anchoredPosition = new Vector2(0, -38);
            artistRect.sizeDelta = new Vector2(0, 25);
            TextMeshProUGUI artist = artistObj.AddComponent<TextMeshProUGUI>();
            artist.text = "Artist Name";
            artist.fontSize = 14;
            artist.alignment = TextAlignmentOptions.Left;
            artist.color = new Color(0.7f, 0.7f, 0.7f, 1f);
            artist.overflowMode = TextOverflowModes.Ellipsis;

            GameObject durationObj = new GameObject("DurationText");
            durationObj.transform.SetParent(trackItem.transform, false);
            RectTransform durationRect = durationObj.AddComponent<RectTransform>();
            durationRect.anchorMin = new Vector2(1, 0.5f);
            durationRect.anchorMax = new Vector2(1, 0.5f);
            durationRect.pivot = new Vector2(1, 0.5f);
            durationRect.anchoredPosition = new Vector2(-10, 0);
            durationRect.sizeDelta = new Vector2(50, 30);
            TextMeshProUGUI duration = durationObj.AddComponent<TextMeshProUGUI>();
            duration.text = "00:30";
            duration.fontSize = 13;
            duration.alignment = TextAlignmentOptions.Center;
            duration.color = new Color(0.6f, 0.6f, 0.6f, 1f);

            TrackItemUI trackUI = trackItem.AddComponent<TrackItemUI>();

            SerializedObject so = new SerializedObject(trackUI);
            so.FindProperty("titleText").objectReferenceValue = title;
            so.FindProperty("artistText").objectReferenceValue = artist;
            so.FindProperty("durationText").objectReferenceValue = duration;
            so.FindProperty("coverImage").objectReferenceValue = coverImage;
            so.FindProperty("playButton").objectReferenceValue = button;
            so.ApplyModifiedProperties();

            PrefabUtility.SaveAsPrefabAsset(trackItem, prefabPath);
            DestroyImmediate(trackItem);

            Debug.Log($"✅ TrackItem prefab пересоздан: {prefabPath}");
            AssetDatabase.Refresh();

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            Selection.activeObject = prefab;
            EditorGUIUtility.PingObject(prefab);
            
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
            {
                var uiController = canvas.GetComponent<Yafy.UI.YafyUIController>();
                if (uiController != null)
                {
                    SerializedObject uiSO = new SerializedObject(uiController);
                    uiSO.FindProperty("trackItemPrefab").objectReferenceValue = prefab;
                    uiSO.ApplyModifiedProperties();
                    Debug.Log("✅ Префаб автоматически подключен к YafyUIController");
                }
            }
        }
    }
}
#endif