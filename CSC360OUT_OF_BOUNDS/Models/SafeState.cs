namespace CSC360OUT_OF_BOUNDS.Models;

// CONCRETE STATE - nothing is currently near the player
public class SafeState : IStillLifeState
{
    public string Message => "There is nothing nearby.";
    public IStillLifeState Advance() => new WarningState();
}
