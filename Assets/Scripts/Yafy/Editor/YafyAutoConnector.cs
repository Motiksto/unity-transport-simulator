#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Yafy.UI;

namespace Yafy.Editor
{
    public class YafyAutoConnector : EditorWindow
    {
        [MenuItem("Tools/Yafy/Auto Connect UI")]
        public static void AutoConnectUI()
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

            ConnectField(so, "searchField", FindComponentInChildren<TMP_InputField>(canvas.transform, "SearchField"));
            ConnectField(so, "searchButton", FindComponentInChildren<Button>(canvas.transform, "SearchButton"));
            ConnectField(so, "searchPanel", FindGameObjectInChildren(canvas.transform, "SearchPanel"));

            ConnectField(so, "resultsScrollView", FindComponentInChildren<ScrollRect>(canvas.transform, "ResultsScrollView"));
            ConnectField(so, "resultsContent", FindTransformInChildren(canvas.transform, "Content"));

            ConnectField(so, "playerPanel", FindGameObjectInChildren(canvas.transform, "PlayerPanel"));
            ConnectField(so, "albumArt", FindComponentInChildren<RawImage>(canvas.transform, "AlbumArt"));
            ConnectField(so, "trackTitle", FindComponentInChildren<TextMeshProUGUI>(canvas.transform, "TrackTitle"));
            ConnectField(so, "trackArtist", FindComponentInChildren<TextMeshProUGUI>(canvas.transform, "TrackArtist"));
            ConnectField(so, "progressSlider", FindComponentInChildren<Slider>(canvas.transform, "ProgressSlider"));
            ConnectField(so, "currentTimeText", FindComponentInChildren<TextMeshProUGUI>(canvas.transform, "CurrentTime"));
            ConnectField(so, "durationText", FindComponentInChildren<TextMeshProUGUI>(canvas.transform, "Duration"));
            ConnectField(so, "playPauseButton", FindComponentInChildren<Button>(canvas.transform, "PlayPauseButton"));
            ConnectField(so, "playPauseButtonText", FindComponentInChildren<TextMeshProUGUI>(canvas.transform, "PlayPauseButtonText"));

            ConnectField(so, "loadingIndicator", FindGameObjectInChildren(canvas.transform, "LoadingIndicator"));

            string prefabPath = "Assets/Prefabs/Yafy/TrackItem.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab != null)
            {
                ConnectField(so, "trackItemPrefab", prefab);
            }

            so.ApplyModifiedProperties();

            Debug.Log("✅ UI автоматически подключен!");
            EditorUtility.SetDirty(uiController);
        }

        private static void ConnectField(SerializedObject so, string fieldName, Object value)
        {
            if (value != null)
            {
                SerializedProperty prop = so.FindProperty(fieldName);
                if (prop != null)
                {
                    prop.objectReferenceValue = value;
                    Debug.Log($"✅ Подключено: {fieldName} = {value.name}");
                }
            }
            else
            {
                Debug.LogWarning($"⚠️ Не найдено: {fieldName}");
            }
        }

        private static T FindComponentInChildren<T>(Transform parent, string name) where T : Component
        {
            foreach (T component in parent.GetComponentsInChildren<T>(true))
            {
                if (component.gameObject.name == name)
                {
                    return component;
                }
            }
            return null;
        }

        private static GameObject FindGameObjectInChildren(Transform parent, string name)
        {
            foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
            {
                if (child.gameObject.name == name)
                {
                    return child.gameObject;
                }
            }
            return null;
        }

        private static Transform FindTransformInChildren(Transform parent, string name)
        {
            foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
            {
                if (child.gameObject.name == name)
                {
                    return child;
                }
            }
            return null;
        }
    }
}
#endif