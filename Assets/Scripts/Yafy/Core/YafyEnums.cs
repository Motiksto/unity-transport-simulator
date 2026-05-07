namespace Yafy.Core

{
    public enum PlayState
    {
        Idle,
        Loading,
        Playing,
        Paused,
        Stopped,
        Error
    }

    public enum MusicSource
    {
        Deezer,
        iTunes,
        SoundCloud
    }

    public enum UIState
    {
        Idle,
        Searching,
        ShowingResults,
        Playing,
        Error
    }
}