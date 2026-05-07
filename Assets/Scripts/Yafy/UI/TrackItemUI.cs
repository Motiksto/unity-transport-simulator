using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Yafy.Core;
using Yafy.Data;
using Yafy.Utils;

namespace Yafy.UI
{
    public class TrackItemUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI titleText;
        [SerializeField] private TextMeshProUGUI artistText;
        [SerializeField] private TextMeshProUGUI durationText;
        [SerializeField] private RawImage coverImage;
        [SerializeField] private Button playButton;

        private Track track;

        public void Setup(Track track, CoverManager coverManager)
        {
            this.track = track;

            if (titleText != null)
            {
                titleText.text = track.title;
            }

            if (artistText != null)
            {
                artistText.text = track.artist;
            }

            if (durationText != null)
            {
                durationText.text = track.GetFormattedDuration();
            }

            if (coverImage != null && coverManager != null)
            {
                coverManager.LoadCover(track.coverUrl, coverImage);
            }

            if (playButton != null)
            {
                playButton.onClick.RemoveAllListeners();
                playButton.onClick.AddListener(OnPlayClicked);
            }
        }

        private void OnPlayClicked()
        {
            if (track != null)
            {
                YafyManager.Instance?.SearchController?.SelectTrack(track);
            }
        }
    }
}