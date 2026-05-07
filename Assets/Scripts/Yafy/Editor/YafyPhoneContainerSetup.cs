#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

namespace Yafy.Editor
{
    public class YafyPhoneContainerSetup : EditorWindow
    {
        [MenuItem("Tools/Yafy/Setup Phone Animation")]
        public static void SetupPhoneContainer()
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("Canvas не найден!");
                return;
            }

            GameObject phoneContainer = canvas.transform.Find("PhoneContainer")?.gameObject;
            if (phoneContainer == null)
            {
                phoneContainer = new GameObject("PhoneContainer");
                phoneContainer.transform.SetParent(canvas.transform, false);
                
                RectTransform rect = phoneContainer.AddComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                rect.pivot = new Vector2(0.5f, 0.5f);
                
                Debug.Log("✅ PhoneContainer создан");
            }

            string[] uiElements = { "SearchPanel", "ResultsScrollView", "PlayerPanel", "LoadingIndicator", "Background" };
            int movedCount = 0;
            
            foreach (string elementName in uiElements)
            {
                Transform element = canvas.transform.Find(elementName);
                if (element != null && element.parent == canvas.transform)
                {
                    element.SetParent(phoneContainer.transform, true);
                    movedCount++;
                    Debug.Log($"✅ {elementName} перемещён в PhoneContainer");
                }
            }

            PhoneToggle phoneToggle = FindObjectOfType<PhoneToggle>();
            if (phoneToggle != null)
            {
                SerializedObject so = new SerializedObject(phoneToggle);
                so.FindProperty("phoneCanvas").objectReferenceValue = phoneContainer;
                so.ApplyModifiedProperties();
                Debug.Log("✅ PhoneContainer подключен к PhoneToggle");
            }
            else
            {
                GameObject toggleObj = new GameObject("PhoneController");
                phoneToggle = toggleObj.AddComponent<PhoneToggle>();
                phoneToggle.phoneCanvas = phoneContainer;
                Debug.Log("✅ PhoneController создан и настроен");
            }

            Debug.Log($"✅ Настройка завершена! Перемещено элементов: {movedCount}");
            Debug.Log("Теперь запусти игру и нажми P — телефон должен плавно выезжать!");
            
            EditorUtility.SetDirty(canvas);
            if (phoneToggle != null)
            {
                EditorUtility.SetDirty(phoneToggle);
            }
        }
    }
}
#endif