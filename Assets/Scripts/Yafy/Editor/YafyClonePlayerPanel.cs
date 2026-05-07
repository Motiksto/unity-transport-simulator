#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using System.IO;

namespace Yafy.Editor
{
    public class YafyClonePlayerPanel : EditorWindow
    {
        [MenuItem("Tools/Yafy/Clone Player Panel Settings")]
        public static void ClonePlayerPanel()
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

            Transform existingPanel = phoneContainer.Find("PlayerPanel");
            if (existingPanel == null)
            {
                Debug.LogError("PlayerPanel не найден в PhoneContainer!");
                return;
            }

            GameObject newPanel = Instantiate(existingPanel.gameObject);
            newPanel.name = "PlayerPanel";
            newPanel.SetActive(false);

            DestroyImmediate(existingPanel.gameObject);

            newPanel.transform.SetParent(phoneContainer, false);
            newPanel.transform.SetSiblingIndex(phoneContainer.childCount - 1);

            string prefabPath = "Assets/Prefabs/Yafy/PlayerPanel.prefab";
            
            if (File.Exists(prefabPath))
            {
                AssetDatabase.DeleteAsset(prefabPath);
            }

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(newPanel, prefabPath);
            
            Debug.Log($"✅ PlayerPanel префаб пересоздан: {prefabPath}");
            Debug.Log("✅ PlayerPanel в сцене теперь неактивен по умолчанию");
            
            AssetDatabase.Refresh();
            Selection.activeObject = prefab;
            EditorGUIUtility.PingObject(prefab);
            
            var uiController = canvas.GetComponent<Yafy.UI.YafyUIController>();
            if (uiController != null)
            {
                SerializedObject so = new SerializedObject(uiController);
                so.FindProperty("playerPanel").objectReferenceValue = newPanel;
                so.ApplyModifiedProperties();
                Debug.Log("✅ PlayerPanel переподключен к YafyUIController");
            }
            
            EditorUtility.SetDirty(phoneContainer.gameObject);
        }
    }
}
#endif