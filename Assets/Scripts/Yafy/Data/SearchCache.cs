using System;
using System.Collections.Generic;

namespace Yafy.Data
{
    [Serializable]
    public class SearchCache
    {
        public string query;
        public List<Track> results;
        public float timestamp;

        public SearchCache(string query, List<Track> results, float timestamp)
        {
            this.query = query;
            this.results = results;
            this.timestamp = timestamp;
        }

        public bool IsExpired(float currentTime, float expirationTime = 300f)
        {
            return (currentTime - timestamp) > expirationTime;
        }
    }
}