using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using Yafy.Core;

namespace Yafy.Controllers
{
    public class CustomBackendManager : MonoBehaviour
    {
        [SerializeField] private string backendUrl = "https://yafy-backend.vercel.app/api/audio";
        private const int REQUEST_TIMEOUT = 30;

        public void SetBackendUrl(string url)
        {
            backendUrl = url;
        }

        public void GetAudioUrl(string videoId, Action<string> onSuccess, Action<string> onError)
        {
            StartCoroutine(GetAudioUrlCoroutine(videoId, onSuccess, onError));
        }

        private IEnumerator GetAudioUrlCoroutine(string videoId, Action<string> onSuccess, Action<string> onError)
        {
            if (string.IsNullOrEmpty(videoId))
            {
                YafyManager.Instance?.LogError("Video ID is empty!");
                onError?.Invoke("Video ID is empty");
                yield break;
            }

            string apiUrl = $"{backendUrl}/{videoId}";
            YafyManager.Instance?.Log($"Video ID: {videoId}");
            YafyManager.Instance?.Log($"Full API URL: {apiUrl}");

            using (UnityWebRequest request = UnityWebRequest.Get(apiUrl))
            {
                request.timeout = REQUEST_TIMEOUT;
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        string json = request.downloadHandler.text;
                        YafyManager.Instance?.Log($"Backend response status: {request.responseCode}");
                        YafyManager.Instance?.Log($"Backend response length: {json.Length}");
                        YafyManager.Instance?.Log($"Backend response: {json.Substring(0, Mathf.Min(500, json.Length))}");

                        BackendResponse response = JsonUtility.FromJson<BackendResponse>(json);

                        if (response.status == "success" && !string.IsNullOrEmpty(response.url))
                        {
                            YafyManager.Instance?.Log($"Audio URL found: {response.url}");
                            onSuccess?.Invoke(response.url);
                        }
                        else
                        {
                            string error = $"Backend error: {response.message}";
                            YafyManager.Instance?.LogError(error);
                            onError?.Invoke(error);
                        }
                    }
                    catch (Exception e)
                    {
                        YafyManager.Instance?.LogError($"Error parsing backend response: {e.Message}");
                        onError?.Invoke(e.Message);
                    }
                }
                else
                {
                    string error = $"Backend request failed: {request.error}";
                    YafyManager.Instance?.LogError(error);
                    onError?.Invoke(error);
                }
            }
        }
    }

    [Serializable]
    public class BackendResponse
    {
        public string status;
        public string url;
        public string title;
        public int duration;
        public string message;
    }
}