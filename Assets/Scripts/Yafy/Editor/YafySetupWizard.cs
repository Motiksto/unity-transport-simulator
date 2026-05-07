#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using Yafy.Core;

namespace Yafy.Editor
{
    public class YafySetupWizard : EditorWindow
    {
        [MenuItem("Tools/Yafy/Setup Wizard")]
        public static void ShowWindow()
        {
            GetWindow<YafySetupWizard>("Yafy Setup");
        }

        private void OnGUI()
        {
            GUILayout.Label("Yafy Music Player Setup", EditorStyles.boldLabel);
            GUILayout.Space(10);

            if (GUILayout.Button("Create YafyManager in Scene", GUILayout.Height(30)))
            {
                CreateYafyManager();
            }

            GUILayout.Space(10);

            if (GUILayout.Button("Create EventBus in Scene", GUILayout.Height(30)))
            {
                CreateEventBus();
            }

            GUILayout.Space(20);
            GUILayout.Label("Instructions:", EditorStyles.boldLabel);
            GUILayout.Label("1. Click 'Create YafyManager in Scene'");
            GUILayout.Label("2. Click 'Create EventBus in Scene'");
            GUILayout.Label("3. Create UI manually or use another tool");
            GUILayout.Label("4. Add YafyUIController to your Canvas");
            GUILayout.Label("5. Assign UI references in Inspector");
        }

        private void CreateYafyManager()
        {
            GameObject existing = GameObject.Find("YafyManager");
            if (existing != null)
            {
                Debug.LogWarning("YafyManager already exists in scene");
                Selection.activeGameObject = existing;
                return;
            }

            GameObject manager = new GameObject("YafyManager");
            manager.AddComponent<YafyManager>();
            Selection.activeGameObject = manager;
            Debug.Log("YafyManager created successfully");
        }

        private void CreateEventBus()
        {
            GameObject existing = GameObject.Find("YafyEventBus");
            if (existing != null)
            {
                Debug.LogWarning("YafyEventBus already exists in scene");
                Selection.activeGameObject = existing;
                return;
            }

            GameObject eventBus = new GameObject("YafyEventBus");
            eventBus.AddComponent<YafyEventBus>();
            Selection.activeGameObject = eventBus;
            Debug.Log("YafyEventBus created successfully");
        }
    }
}
#endif