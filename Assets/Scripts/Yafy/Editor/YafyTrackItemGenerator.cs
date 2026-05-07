#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Yafy.UI;
using System.IO;

namespace Yafy.Editor
{
    public class YafyTrackItemGenerator : EditorWindow
    {
        [MenuItem("Tools/Yafy/Create TrackItem Prefab")]
        public static void CreateTrackItemPrefab()
        {
            GameObject trackItem = new GameObject("TrackItem");
            RectTransform rect = trackItem.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(0, 80);

            Image bg = trackItem.AddComponent<Image>();
            bg.color = new Color(0.95f, 0.95f, 0.95f, 1f);

            Button button = trackItem.AddComponent<Button>();
            trackItem.AddComponent<TrackItemUI>();

            GameObject cover = new GameObject("CoverImage");
            cover.transform.SetParent(trackItem.transform, false);
            RectTransform coverRect = cover.AddComponent<RectTransform>();
            coverRect.anchorMin = new Vector2(0, 0.5f);
            coverRect.anchorMax = new Vector2(0, 0.5f);
            coverRect.pivot = new Vector2(0, 0.5f);
            coverRect.anchoredPosition = new Vector2(10, 0);
            coverRect.sizeDelta = new Vector2(60, 60);
            cover.AddComponent<RawImage>();

            GameObject infoPanel = new GameObject("InfoPanel");
            infoPanel.transform.SetParent(trackItem.transform, false);
            RectTransform infoRect = infoPanel.AddComponent<RectTransform>();
            infoRect.anchorMin = new Vector2(0, 0);
            infoRect.anchorMax = new Vector2(1, 1);
            infoRect.offsetMin = new Vector2(80, 10);
            infoRect.offsetMax = new Vector2(-80, -10);

            GameObject titleObj = new GameObject("TitleText");
            titleObj.transform.SetParent(infoPanel.transform, false);
            RectTransform titleRect = titleObj.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 1);
            titleRect.anchorMax = new Vector2(1, 1);
            titleRect.pivot = new Vector2(0, 1);
            titleRect.anchoredPosition = new Vector2(0, -5);
            titleRect.sizeDelta = new Vector2(0, 25);
            TextMeshProUGUI title = titleObj.AddComponent<TextMeshProUGUI>();
            title.text = "Track Title";
            title.fontSize = 16;
            title.fontStyle = FontStyles.Bold;
            title.alignment = TextAlignmentOptions.Left;
            title.color = Color.black;

            GameObject artistObj = new GameObject("ArtistText");
            artistObj.transform.SetParent(infoPanel.transform, false);
            RectTransform artistRect = artistObj.AddComponent<RectTransform>();
            artistRect.anchorMin = new Vector2(0, 1);
            artistRect.anchorMax = new Vector2(1, 1);
            artistRect.pivot = new Vector2(0, 1);
            artistRect.anchoredPosition = new Vector2(0, -30);
            artistRect.sizeDelta = new Vector2(0, 20);
            TextMeshProUGUI artist = artistObj.AddComponent<TextMeshProUGUI>();
            artist.text = "Artist Name";
            artist.fontSize = 14;
            artist.alignment = TextAlignmentOptions.Left;
            artist.color = new Color(0.4f, 0.4f, 0.4f, 1f);

            GameObject durationObj = new GameObject("DurationText");
            durationObj.transform.SetParent(trackItem.transform, false);
            RectTransform durationRect = durationObj.AddComponent<RectTransform>();
            durationRect.anchorMin = new Vector2(1, 0.5f);
            durationRect.anchorMax = new Vector2(1, 0.5f);
            durationRect.pivot = new Vector2(1, 0.5f);
            durationRect.anchoredPosition = new Vector2(-10, 0);
            durationRect.sizeDelta = new Vector2(60, 30);
            TextMeshProUGUI duration = durationObj.AddComponent<TextMeshProUGUI>();
            duration.text = "00:30";
            duration.fontSize = 12;
            duration.alignment = TextAlignmentOptions.Right;
            duration.color = new Color(0.5f, 0.5f, 0.5f, 1f);

            string prefabPath = "Assets/Prefabs/Yafy";
            if (!Directory.Exists(prefabPath))
            {
                Directory.CreateDirectory(prefabPath);
            }

            string fullPath = $"{prefabPath}/TrackItem.prefab";
            PrefabUtility.SaveAsPrefabAsset(trackItem, fullPath);
            DestroyImmediate(trackItem);

            Debug.Log($"✅ TrackItem prefab created at: {fullPath}");
            AssetDatabase.Refresh();

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(fullPath);
            Selection.activeObject = prefab;
            EditorGUIUtility.PingObject(prefab);
        }
    }
}
#endif