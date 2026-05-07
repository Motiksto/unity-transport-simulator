using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using Yafy.Core;
using Yafy.Data;

namespace Yafy.Controllers
{
    public class YouTubeManager : MonoBehaviour
    {
        private const string YOUTUBE_API_KEY = "AIzaSyAMcC4Zr2jscc0FxtrSbkC_T_dSWruLJck";
        private const string YOUTUBE_SEARCH_URL = "https://www.googleapis.com/youtube/v3/search";
        private const int REQUEST_TIMEOUT = 15;

        private UnityWebRequest currentRequest;
        private Coroutine searchCoroutine;

        public void SearchTracks(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                YafyManager.Instance?.LogError("YouTube search query is empty");
                return;
            }

            if (currentRequest != null)
            {
                currentRequest.Abort();
                currentRequest.Dispose();
            }

            if (searchCoroutine != null)
            {
                StopCoroutine(searchCoroutine);
            }

            searchCoroutine = StartCoroutine(PerformSearch(query));
        }

        private IEnumerator PerformSearch(string query)
        {
            YafyManager.Instance?.Log($"Searching YouTube for: {query}");

            string searchQuery = $"{query} audio";
            string escapedQuery = UnityWebRequest.EscapeURL(searchQuery);
            string url = $"{YOUTUBE_SEARCH_URL}?part=snippet&q={escapedQuery}&type=video&videoCategoryId=10&maxResults=20&key={YOUTUBE_API_KEY}";

            using (currentRequest = UnityWebRequest.Get(url))
            {
                currentRequest.timeout = REQUEST_TIMEOUT;
                yield return currentRequest.SendWebRequest();

                if (currentRequest.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        string json = currentRequest.downloadHandler.text;
                        YouTubeSearchResponse response = JsonUtility.FromJson<YouTubeSearchResponse>(json);

                        if (response.items == null || response.items.Length == 0)
                        {
                            YafyManager.Instance?.Log($"No YouTube results found for: {query}");
                            YafyEventBus.Instance?.OnSearchComplete?.Invoke(new List<Track>());
                            yield break;
                        }

                        List<Track> tracks = response.items
                            .Where(item => item.id != null && !string.IsNullOrEmpty(item.id.videoId))
                            .Select(ConvertToTrack)
                            .Where(t => t.IsValid())
                            .ToList();

                        YafyManager.Instance?.Log($"Found {tracks.Count} YouTube tracks for: {query}");
                        YafyEventBus.Instance?.OnSearchComplete?.Invoke(tracks);
                    }
                    catch (Exception e)
                    {
                        YafyManager.Instance?.LogError($"YouTube JSON parsing error: {e.Message}");
                        YafyEventBus.Instance?.OnError?.Invoke($"Failed to parse YouTube results: {e.Message}");
                    }
                }
                else
                {
                    string errorMessage = $"YouTube search failed: {currentRequest.error}";
                    YafyManager.Instance?.LogError(errorMessage);
                    YafyEventBus.Instance?.OnError?.Invoke(errorMessage);
                }
            }

            currentRequest = null;
        }

        private Track ConvertToTrack(YouTubeSearchItem item)
        {
            string videoId = item.id.videoId;
            string title = CleanTitle(item.snippet.title);
            string artist = item.snippet.channelTitle;
            string coverUrl = item.snippet.thumbnails?.high?.url 
                           ?? item.snippet.thumbnails?.medium?.url 
                           ?? item.snippet.thumbnails?.@default?.url;

            return new Track
            {
                id = videoId,
                title = title,
                artist = artist,
                preview = $"https://www.youtube.com/watch?v={videoId}",
                coverUrl = coverUrl,
                duration = 0,
                deezerUrl = $"https://www.youtube.com/watch?v={videoId}"
            };
        }

        private string CleanTitle(string title)
        {
            string[] removePatterns = new string[] 
            { 
                "(Official Video)", "(Official Audio)", "(Official Music Video)",
                "[Official Video]", "[Official Audio]", "[Official Music Video]",
                "(Lyrics)", "[Lyrics]", "(Audio)", "[Audio]",
                "(HD)", "[HD]", "(HQ)", "[HQ]"
            };

            foreach (string pattern in removePatterns)
            {
                title = title.Replace(pattern, "", StringComparison.OrdinalIgnoreCase);
            }

            return title.Trim();
        }

        private void OnDestroy()
        {
            if (currentRequest != null)
            {
                currentRequest.Abort();
                currentRequest.Dispose();
            }
        }
    }
}