namespace RobotRescue;

/// <summary>
/// A snapshot of the current game state.
/// Changing it must not alter the running game.
/// Do not rename or remove the public properties in this class.
/// </summary>
public class GameState
{
    public int Row { get; set; }
    public int Column { get; set; }
    public int Energy { get; set; }
    public int DataCollected { get; set; }
    public int TotalDataModules { get; set; }
    public bool HasWon { get; set; }
    public bool HasLost { get; set; }
}
