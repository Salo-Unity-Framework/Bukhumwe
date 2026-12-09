/// <summary>
/// The stage of a Gameplay run
/// </summary>
public enum RunState
{
    None = 0,
    Intro = 1,  // The time before actual gameplay starts
    Play = 2,   // Normal gameplay
    Outro = 3,  // The player has died. Will go to title scene soon
}
