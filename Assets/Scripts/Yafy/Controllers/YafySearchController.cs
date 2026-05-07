using System.Collections.Generic;
using UnityEngine;
using Yafy.Core;
using Yafy.Data;

namespace Yafy.Controllers
{
    public class YafySearchController : MonoBehaviour
    {
        private List<Track> currentResults = new List<Track>();
        private string lastQuery = "";

        public List<Track> CurrentResults => currentResults;
        public string LastQuery => lastQuery;

        private void Start()
        {
            if (YafyEventBus.Instance != null)
            {
                YafyEventBus.Instance.OnSearchComplete.AddListener(OnSearchCompleted);
            }
        }

        public void Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                YafyManager.Instance?.LogError("Search query is empty");
                return;
            }

            lastQuery = query;
            
            YouTubeManager youtubeManager = YafyManager.Instance?.NetworkManager as YouTubeManager;
            if (youtubeManager != null)
            {
                youtubeManager.SearchTracks(query);
            }
            else
            {
                YafyManager.Instance?.LogError("YouTubeManager not found");
            }
        }

        private void OnSearchCompleted(List<Track> results)
        {
            currentResults = results;
            YafyManager.Instance?.Log($"Search completed: {results.Count} results");
        }

        public void SelectTrack(Track track)
        {
            if (track == null || !track.IsValid())
            {
                YafyManager.Instance?.LogError("Invalid track selected");
                return;
            }

            YafyManager.Instance?.PlayerController?.PlayTrack(track);
        }

        public void ClearResults()
        {
            currentResults.Clear();
            lastQuery = "";
        }

        private void OnDestroy()
        {
            if (YafyEventBus.Instance != null)
            {
                YafyEventBus.Instance.OnSearchComplete.RemoveListener(OnSearchCompleted);
            }
        }
    }
}