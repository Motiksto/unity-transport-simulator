using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using Yafy.Core;

namespace Yafy.Utils
{
    public class CoverManager : MonoBehaviour
    {
        private Dictionary<string, Texture2D> textureCache = new Dictionary<string, Texture2D>();
        private Dictionary<string, Coroutine> pendingDownloads = new Dictionary<string, Coroutine>();

        public void LoadCover(string url, RawImage targetImage, Action<Texture2D> onComplete = null)
        {
            if (string.IsNullOrEmpty(url))
            {
                YafyManager.Instance?.LogError("Cover URL is empty");
                return;
            }

            if (textureCache.TryGetValue(url, out Texture2D cached))
            {
                if (targetImage != null)
                {
                    targetImage.texture = cached;
                }
                onComplete?.Invoke(cached);
                return;
            }

            if (pendingDownloads.ContainsKey(url))
            {
                return;
            }

            Coroutine coro = StartCoroutine(DownloadCover(url, targetImage, onComplete));
            pendingDownloads[url] = coro;
        }

        private IEnumerator DownloadCover(string url, RawImage targetImage, Action<Texture2D> onComplete)
        {
            using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(url))
            {
                request.timeout = 5;
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    Texture2D texture = DownloadHandlerTexture.GetContent(request);
                    textureCache[url] = texture;

                    if (targetImage != null)
                    {
                        targetImage.texture = texture;
                    }

                    onComplete?.Invoke(texture);
                    YafyManager.Instance?.Log($"Cover loaded: {url}");
                }
                else
                {
                    YafyManager.Instance?.LogError($"Failed to load cover: {request.error}");
                    onComplete?.Invoke(null);
                }

                pendingDownloads.Remove(url);
            }
        }

        public void ClearCache()
        {
            foreach (var texture in textureCache.Values)
            {
                if (texture != null)
                {
                    Destroy(texture);
                }
            }
            textureCache.Clear();
            YafyManager.Instance?.Log("Cover cache cleared");
        }

        private void OnDestroy()
        {
            ClearCache();
        }
    }
}