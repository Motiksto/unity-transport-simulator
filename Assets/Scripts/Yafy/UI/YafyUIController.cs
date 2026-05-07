using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Yafy.Core;
using Yafy.Data;
using Yafy.Utils;

namespace Yafy.UI
{
    public class YafyUIController : MonoBehaviour
    {
        [Header("Search Panel")]
        [SerializeField] private TMP_InputField searchField;
        [SerializeField] private Button searchButton;
        [SerializeField] private GameObject searchPanel;

        [Header("Results Panel")]
        [SerializeField] private ScrollRect resultsScrollView;
        [SerializeField] private Transform resultsContent;
        [SerializeField] private GameObject trackItemPrefab;

        [Header("Player Panel")]
        [SerializeField] private GameObject playerPanel;
        [SerializeField] private RawImage albumArt;
        [SerializeField] private TextMeshProUGUI trackTitle;
        [SerializeField] private TextMeshProUGUI trackArtist;
        [SerializeField] private Slider progressSlider;
        [SerializeField] private TextMeshProUGUI currentTimeText;
        [SerializeField] private TextMeshProUGUI durationText;
        [SerializeField] private Button playPauseButton;
        [SerializeField] private TextMeshProUGUI playPauseButtonText;

        [Header("Loading")]
        [SerializeField] private GameObject loadingIndicator;

        [Header("Logo")]
        [SerializeField] private RawImage logoImage;

        private List<GameObject> trackItems = new List<GameObject>();
        private CoverManager coverManager;
        private bool isUpdatingSlider = false;

        private void Start()
        {
            coverManager = gameObject.AddComponent<CoverManager>();
            InitializeUI();
            SubscribeToEvents();
            ResetPlayerPanel();
        }

        private void ResetPlayerPanel()
        {
            if (playerPanel != null)
            {
                playerPanel.SetActive(false);
            }

            if (trackTitle != null)
            {
                trackTitle.text = "";
            }

            if (trackArtist != null)
            {
                trackArtist.text = "";
            }

            if (currentTimeText != null)
            {
                currentTimeText.text = "0:00";
            }

            if (durationText != null)
            {
                durationText.text = "0:00";
            }

            if (progressSlider != null)
            {
                progressSlider.value = 0;
            }

            if (albumArt != null)
            {
                albumArt.texture = null;
            }
        }

        private void InitializeUI()
        {
            if (searchButton != null)
            {
                searchButton.onClick.AddListener(OnSearchButtonClicked);
            }

            if (searchField != null)
            {
                searchField.onSubmit.AddListener(OnSearchSubmit);
            }

            if (playPauseButton != null)
            {
                playPauseButton.onClick.AddListener(OnPlayPauseClicked);
            }

            if (progressSlider != null)
            {
                progressSlider.onValueChanged.AddListener(OnSliderValueChanged);
            }

            if (playerPanel != null)
            {
                playerPanel.SetActive(false);
            }

            if (loadingIndicator != null)
            {
                loadingIndicator.SetActive(false);
            }

            YafyManager.Instance?.Log("UI Controller initialized");
        }

        private void SubscribeToEvents()
        {
            if (YafyEventBus.Instance != null)
            {
                YafyEventBus.Instance.OnSearchStarted.AddListener(OnSearchStarted);
                YafyEventBus.Instance.OnSearchComplete.AddListener(OnSearchComplete);
                YafyEventBus.Instance.OnTrackSelected.AddListener(OnTrackSelected);
                YafyEventBus.Instance.OnPlayStateChanged.AddListener(OnPlayStateChanged);
                YafyEventBus.Instance.OnPlaybackProgress.AddListener(OnPlaybackProgress);
                YafyEventBus.Instance.OnError.AddListener(OnError);
            }
        }

        private void OnSearchButtonClicked()
        {
            if (searchField != null && !string.IsNullOrWhiteSpace(searchField.text))
            {
                YafyManager.Instance?.SearchController?.Search(searchField.text);
            }
        }

        private void OnSearchSubmit(string query)
        {
            if (!string.IsNullOrWhiteSpace(query))
            {
                YafyManager.Instance?.SearchController?.Search(query);
            }
        }

        private void OnSearchStarted()
        {
            if (loadingIndicator != null)
            {
                loadingIndicator.SetActive(true);
            }
            ClearResults();
        }

        private void OnSearchComplete(List<Track> tracks)
        {
            if (loadingIndicator != null)
            {
                loadingIndicator.SetActive(false);
            }

            ClearResults();

            if (tracks == null || tracks.Count == 0)
            {
                YafyManager.Instance?.Log("No tracks found");
                return;
            }

            foreach (Track track in tracks)
            {
                CreateTrackItem(track);
            }
        }

        private void CreateTrackItem(Track track)
        {
            if (trackItemPrefab == null || resultsContent == null)
            {
                YafyManager.Instance?.LogError("Track item prefab or results content is not assigned");
                return;
            }

            GameObject item = Instantiate(trackItemPrefab, resultsContent);
            trackItems.Add(item);

            TrackItemUI trackUI = item.GetComponent<TrackItemUI>();
            if (trackUI != null)
            {
                trackUI.Setup(track, coverManager);
            }
            else
            {
                YafyManager.Instance?.LogError("TrackItemUI component not found on prefab");
            }
        }

        private void ClearResults()
        {
            foreach (GameObject item in trackItems)
            {
                Destroy(item);
            }
            trackItems.Clear();
        }

        private void OnTrackSelected(Track track)
        {
            if (playerPanel != null)
            {
                playerPanel.SetActive(true);
            }

            if (trackTitle != null)
            {
                trackTitle.text = track.title;
            }

            if (trackArtist != null)
            {
                trackArtist.text = track.artist;
            }

            if (durationText != null)
            {
                durationText.text = track.GetFormattedDuration();
            }

            if (albumArt != null && coverManager != null)
            {
                coverManager.LoadCover(track.coverUrl, albumArt);
            }
        }

        private void OnPlayStateChanged(PlayState state)
        {
            if (playPauseButtonText != null)
            {
                playPauseButtonText.text = state == PlayState.Playing ? "||" : ">";
            }

            if (loadingIndicator != null)
            {
                loadingIndicator.SetActive(state == PlayState.Loading);
            }

            if (playerPanel != null)
            {
                bool shouldShowPlayer = state == PlayState.Playing || state == PlayState.Paused || state == PlayState.Loading;
                playerPanel.SetActive(shouldShowPlayer);
            }
        }

        private void OnPlaybackProgress(float progress)
        {
            if (progressSlider != null && !isUpdatingSlider)
            {
                progressSlider.value = progress;
            }

            if (currentTimeText != null && YafyManager.Instance?.PlayerController != null)
            {
                float currentTime = YafyManager.Instance.PlayerController.CurrentTime;
                int minutes = Mathf.FloorToInt(currentTime / 60f);
                int seconds = Mathf.FloorToInt(currentTime % 60f);
                currentTimeText.text = $"{minutes:00}:{seconds:00}";
            }
        }

        private void OnSliderValueChanged(float value)
        {
            if (isUpdatingSlider && YafyManager.Instance?.PlayerController != null)
            {
                YafyManager.Instance.PlayerController.Seek(value);
            }
        }

        private void OnPlayPauseClicked()
        {
            YafyManager.Instance?.PlayerController?.TogglePlayPause();
        }

        private void OnError(string errorMessage)
        {
            Debug.LogError($"[Yafy UI] Error: {errorMessage}");
            if (loadingIndicator != null)
            {
                loadingIndicator.SetActive(false);
            }
            
            if (trackTitle != null)
            {
                trackTitle.text = "Ошибка воспроизведения";
            }
            if (trackArtist != null)
            {
                trackArtist.text = errorMessage;
            }
        }

        public void OnSliderPointerDown()
        {
            isUpdatingSlider = true;
        }

        public void OnSliderPointerUp()
        {
            isUpdatingSlider = false;
        }

        private void OnDestroy()
        {
            if (YafyEventBus.Instance != null)
            {
                YafyEventBus.Instance.OnSearchStarted.RemoveListener(OnSearchStarted);
                YafyEventBus.Instance.OnSearchComplete.RemoveListener(OnSearchComplete);
                YafyEventBus.Instance.OnTrackSelected.RemoveListener(OnTrackSelected);
                YafyEventBus.Instance.OnPlayStateChanged.RemoveListener(OnPlayStateChanged);
                YafyEventBus.Instance.OnPlaybackProgress.RemoveListener(OnPlaybackProgress);
                YafyEventBus.Instance.OnError.RemoveListener(OnError);
            }
        }
    }
}