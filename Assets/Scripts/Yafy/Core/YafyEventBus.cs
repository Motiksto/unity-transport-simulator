using System.Collections.Generic;


using UnityEngine;
using UnityEngine.Events;
using Yafy.Data;

namespace Yafy.Core
{
    [System.Serializable]
    public class TrackListEvent : UnityEvent<List<Track>> { }

    [System.Serializable]
    public class TrackEvent : UnityEvent<Track> { }

    [System.Serializable]
    public class PlayStateEvent : UnityEvent<PlayState> { }

    [System.Serializable]
    public class ErrorEvent : UnityEvent<string> { }

    [System.Serializable]
    public class ProgressEvent : UnityEvent<float> { }

    public class YafyEventBus : MonoBehaviour
    {
        public static YafyEventBus Instance { get; private set; }

        public TrackListEvent OnSearchComplete = new TrackListEvent();
        public TrackEvent OnTrackSelected = new TrackEvent();
        public PlayStateEvent OnPlayStateChanged = new PlayStateEvent();
        public ErrorEvent OnError = new ErrorEvent();
        public ProgressEvent OnPlaybackProgress = new ProgressEvent();
        public UnityEvent OnSearchStarted = new UnityEvent();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}