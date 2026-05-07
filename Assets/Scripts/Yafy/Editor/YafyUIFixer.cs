#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

namespace Yafy.Editor
{
    public class YafyUIFixer : EditorWindow
    {
        [MenuItem("Tools/Yafy/Fix UI Layout")]
        public static void FixUILayout()
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("Canvas не найден!");
                return;
            }

            Transform resultsScrollView = canvas.transform.Find("ResultsScrollView");
            if (resultsScrollView != null)
            {
                RectTransform rect = resultsScrollView.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.05f, 0.15f);
                rect.anchorMax = new Vector2(0.95f, 0.85f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                
                ScrollRect scroll = resultsScrollView.GetComponent<ScrollRect>();
                if (scroll != null)
                {
                    scroll.movementType = ScrollRect.MovementType.Elastic;
                    scroll.scrollSensitivity = 30;
                }
                
                Debug.Log("✅ ResultsScrollView исправлен");
            }

            Transform searchPanel = canvas.transform.Find("SearchPanel");
            if (searchPanel != null)
            {
                RectTransform rect = searchPanel.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.05f, 0.9f);
                rect.anchorMax = new Vector2(0.95f, 0.98f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                
                Debug.Log("✅ SearchPanel исправлен");
            }

            Transform playerPanel = canvas.transform.Find("PlayerPanel");
            if (playerPanel != null)
            {
                RectTransform rect = playerPanel.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.05f, 0.02f);
                rect.anchorMax = new Vector2(0.95f, 0.12f);
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                
                Debug.Log("✅ PlayerPanel исправлен");
            }

            Transform content = canvas.transform.Find("ResultsScrollView/Viewport/Content");
            if (content != null)
            {
                VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>();
                if (layout != null)
                {
                    layout.spacing = 10;
                    layout.padding = new RectOffset(10, 10, 10, 10);
                    layout.childControlHeight = false;
                    layout.childControlWidth = true;
                    layout.childForceExpandHeight = false;
                    layout.childForceExpandWidth = true;
                }
                
                Debug.Log("✅ Content layout исправлен");
            }

            Debug.Log("✅ UI Layout исправлен! Попробуй поиск снова.");
            EditorUtility.SetDirty(canvas);
        }
    }
}
#endif