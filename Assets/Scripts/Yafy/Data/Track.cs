using System;

namespace Yafy.Data
{
    [Serializable]
    public class Track
    {
        public string id;
        public string title;
        public string artist;
        public string preview;
        public string coverUrl;
        public int duration;
        public string deezerUrl;

        public bool IsValid()
        {
            return !string.IsNullOrEmpty(title)
                && !string.IsNullOrEmpty(artist)
                && !string.IsNullOrEmpty(preview)
                && !string.IsNullOrEmpty(coverUrl);
        }

        public string GetFormattedDuration()
        {
            TimeSpan time = TimeSpan.FromSeconds(duration);
            return time.ToString(@"mm\:ss");
        }
    }
}