namespace TitanicHook.Core.OsuInterop.Types;

public struct SongData(string action, string title, string artist, string difficulty)
{
    public string ActionType { get; } = action;
    public string Title { get; } = title;
    public string Artist { get; } = artist;
    public string Difficulty { get; } = difficulty;
    public bool IsPlaying { get; } = difficulty != ""; // Bug abuse here. osu! seems to set difficulty to a blank string if the user is not in play mode
}
