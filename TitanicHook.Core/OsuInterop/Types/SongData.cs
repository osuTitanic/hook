namespace TitanicHook.Core.OsuInterop.Types;

public struct SongData(string action, string title, string artist, string difficulty)
{
    public string ActionType { get; } = action;
    public string Title { get; } = title;
    public string Artist { get; } = artist;
    public string Difficulty { get; } = difficulty;
    public bool IsNotIdling { 
        get {
            return ActionType != "listening to";
        }  
    }
}
