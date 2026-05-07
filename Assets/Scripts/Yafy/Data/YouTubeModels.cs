using System;

namespace Yafy.Data
{
    [Serializable]
    public class YouTubeSearchResponse
    {
        public YouTubeSearchItem[] items;
        public string nextPageToken;
        public YouTubePageInfo pageInfo;
    }

    [Serializable]
    public class YouTubeSearchItem
    {
        public YouTubeId id;
        public YouTubeSnippet snippet;
    }

    [Serializable]
    public class YouTubeId
    {
        public string kind;
        public string videoId;
    }

    [Serializable]
    public class YouTubeSnippet
    {
        public string title;
        public string description;
        public string channelTitle;
        public YouTubeThumbnails thumbnails;
    }

    [Serializable]
    public class YouTubeThumbnails
    {
        public YouTubeThumbnail high;
        public YouTubeThumbnail medium;
        public YouTubeThumbnail @default;
    }

    [Serializable]
    public class YouTubeThumbnail
    {
        public string url;
        public int width;
        public int height;
    }

    [Serializable]
    public class YouTubePageInfo
    {
        public int totalResults;
        public int resultsPerPage;
    }
}