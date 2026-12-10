namespace RobotRescue;

/// <summary>
/// The observable result of one movement request.
/// When several conditions apply, select the result using this precedence:
///    1. GameFinished
///    2. Blocked
///    3. InsufficientEnergy
///    4. Won
///    5. Lost
///    6. KeyCollected / BatteryCollected / DataCollected / DoorOpened
///    7. Moved
/// </summary>
public enum MoveResult
{
    /// <summary>The robot moved, but no more specific event occurred.</summary>
    Moved,

    /// <summary>The move was rejected by a wall, boundary, or closed door.</summary>
    Blocked,

    /// <summary>The move collected the destination's data module.</summary>
    DataCollected,

    /// <summary>The robot did not move because it could not pay the move cost.</summary>
    InsufficientEnergy,

    /// <summary>The movement request occurred after the game had ended.</summary>
    GameFinished,

    /// <summary>The move collected and consumed a battery cell.</summary>
    BatteryCollected,

    /// <summary>The move collected a key card.</summary>
    KeyCollected,

    /// <summary>The move opened a locked door and entered it.</summary>
    DoorOpened,

    /// <summary>The successful move completed the rescue objective.</summary>
    Won,

    /// <summary>
    /// The successful move was processed, but the resulting energy was zero
    /// and the rescue objective was not complete.
    /// </summary>
    Lost
}
