using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using Yafy.Core;
using Yafy.Data;

namespace Yafy.Controllers
{
    [RequireComponent(typeof(AudioSource))]
    public class YafyPlayerController : MonoBehaviour
    {
        private AudioSource audioSource;
        private Track currentTrack;
        private Coroutine downloadCoroutine;
        private Coroutine progressCoroutine;
        private float[] spectrumData = new float[256];

        [SerializeField] private float fadeDuration = 0.5f;
        [SerializeField] private float volumeMax = 0.8f;

        public PlayState CurrentState { get; private set; } = PlayState.Idle;
        public Track CurrentTrack => currentTrack;
        public float CurrentTime => audioSource != null ? audioSource.time : 0f;
        public float Duration => audioSource != null && audioSource.clip != null ? audioSource.clip.length : 0f;
        public bool IsPlaying => CurrentState == PlayState.Playing;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            audioSource.playOnAwake = false;
            audioSource.volume = 0f;
        }

        public void PlayTrack(Track track)
        {
            if (track == null || !track.IsValid())
            {
                YafyManager.Instance?.LogError("Invalid track");
                return;
            }

            if (currentTrack?.id == track.id && CurrentState == PlayState.Playing)
            {
                YafyManager.Instance?.Log("Track already playing");
                return;
            }

            StopAllCoroutines();
            downloadCoroutine = StartCoroutine(LoadAndPlayTrack(track));
        }

        private IEnumerator LoadAndPlayTrack(Track track)
        {
            SetState(PlayState.Loading);
            YafyManager.Instance?.Log($"Loading track: {track.title} - {track.artist}");
            
            if (string.IsNullOrEmpty(track.id))
            {
                YafyManager.Instance?.LogError($"Track ID is empty for track: {track.title}");
                YafyEventBus.Instance?.OnError?.Invoke("Не удалось загрузить трек");
                SetState(PlayState.Error);
                yield break;
            }

            CustomBackendManager backendManager = YafyManager.Instance.gameObject.GetComponent<CustomBackendManager>();
            if (backendManager == null)
            {
                backendManager = YafyManager.Instance.gameObject.AddComponent<CustomBackendManager>();
            }

            string audioUrl = null;
            bool urlReceived = false;
            string errorMessage = null;

            backendManager.GetAudioUrl(track.id, 
                (url) => { audioUrl = url; urlReceived = true; },
                (error) => { errorMessage = error; urlReceived = true; }
            );

            yield return new WaitUntil(() => urlReceived);

            if (string.IsNullOrEmpty(audioUrl))
            {
                YafyManager.Instance?.LogError($"Failed to get audio URL: {errorMessage}");
                YafyEventBus.Instance?.OnError?.Invoke("Не удалось получить аудио");
                SetState(PlayState.Error);
                yield break;
            }
            
            YafyManager.Instance?.Log($"Audio URL: {audioUrl}");

            using (UnityWebRequest request = UnityWebRequestMultimedia.GetAudioClip(audioUrl, AudioType.MPEG))
            {
                request.timeout = 15;
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    YafyManager.Instance?.LogError($"Failed to load audio: {request.error}");
                    YafyEventBus.Instance?.OnError?.Invoke($"Failed to load track: {request.error}");
                    SetState(PlayState.Error);
                    yield break;
                }

                AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
                if (clip == null)
                {
                    YafyManager.Instance?.LogError("AudioClip is null");
                    SetState(PlayState.Error);
                    yield break;
                }

                audioSource.clip = clip;
                currentTrack = track;

                SetState(PlayState.Playing);
                yield return StartCoroutine(FadeIn());
                audioSource.Play();

                YafyEventBus.Instance?.OnTrackSelected?.Invoke(track);
                YafyManager.Instance?.Log($"Now playing: {track.title}");

                progressCoroutine = StartCoroutine(UpdateProgress());
            }
        }

        private IEnumerator FadeIn()
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                audioSource.volume = Mathf.Lerp(0f, volumeMax, elapsed / fadeDuration);
                elapsed += Time.deltaTime;
                yield return null;
            }
            audioSource.volume = volumeMax;
        }

        private IEnumerator FadeOut()
        {
            float startVolume = audioSource.volume;
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                audioSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeDuration);
                elapsed += Time.deltaTime;
                yield return null;
            }
            audioSource.volume = 0f;
        }

        private IEnumerator UpdateProgress()
        {
            while (CurrentState == PlayState.Playing)
            {
                if (audioSource.isPlaying)
                {
                    float progress = audioSource.time / audioSource.clip.length;
                    YafyEventBus.Instance?.OnPlaybackProgress?.Invoke(progress);
                }
                yield return new WaitForSeconds(0.1f);
            }
        }

        public void Pause()
        {
            if (CurrentState != PlayState.Playing) return;

            audioSource.Pause();
            SetState(PlayState.Paused);
            YafyManager.Instance?.Log("Playback paused");
        }

        public void Resume()
        {
            if (CurrentState != PlayState.Paused) return;

            audioSource.UnPause();
            SetState(PlayState.Playing);
            progressCoroutine = StartCoroutine(UpdateProgress());
            YafyManager.Instance?.Log("Playback resumed");
        }

        public void Stop()
        {
            StopAllCoroutines();
            StartCoroutine(StopWithFade());
        }

        private IEnumerator StopWithFade()
        {
            if (audioSource.isPlaying)
            {
                yield return StartCoroutine(FadeOut());
            }
            audioSource.Stop();
            audioSource.clip = null;
            currentTrack = null;
            SetState(PlayState.Stopped);
            YafyManager.Instance?.Log("Playback stopped");
        }

        public void TogglePlayPause()
        {
            if (CurrentState == PlayState.Playing)
            {
                Pause();
            }
            else if (CurrentState == PlayState.Paused)
            {
                Resume();
            }
        }

        public void Seek(float normalizedTime)
        {
            if (audioSource.clip != null)
            {
                audioSource.time = Mathf.Clamp(normalizedTime * audioSource.clip.length, 0f, audioSource.clip.length);
            }
        }

        public void GetSpectrumData(ref float[] output)
        {
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.GetSpectrumData(output, 0, FFTWindow.BlackmanHarris);
            }
        }

        private void SetState(PlayState newState)
        {
            if (CurrentState != newState)
            {
                CurrentState = newState;
                YafyEventBus.Instance?.OnPlayStateChanged?.Invoke(newState);
            }
        }

        private void OnDestroy()
        {
            StopAllCoroutines();
            if (audioSource != null && audioSource.clip != null)
            {
                audioSource.Stop();
                audioSource.clip = null;
            }
        }
    }
}