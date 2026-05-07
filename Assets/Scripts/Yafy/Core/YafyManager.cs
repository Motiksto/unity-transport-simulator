using UnityEngine;
using Yafy.Controllers;

namespace Yafy.Core
{
    public class YafyManager : MonoBehaviour
    {
        public static YafyManager Instance { get; private set; }

        public MonoBehaviour NetworkManager { get; private set; }
        public YafyPlayerController PlayerController { get; private set; }
        public YafySearchController SearchController { get; private set; }
        [SerializeField] private bool debugMode = true;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeControllers();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeControllers()
        {
            NetworkManager = gameObject.AddComponent<YouTubeManager>();
            PlayerController = gameObject.AddComponent<YafyPlayerController>();
            SearchController = gameObject.AddComponent<YafySearchController>();

            if (debugMode)
            {
                Debug.Log("[YafyManager] Initialized successfully with YouTube Music");
            }
        }

        public void Log(string message)
        {
            if (debugMode)
            {
                Debug.Log($"[Yafy] {message}");
            }
        }

        public void LogError(string message)
        {
            Debug.LogError($"[Yafy] {message}");
        }
    }
}