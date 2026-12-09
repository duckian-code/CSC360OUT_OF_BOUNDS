namespace CSC360OUT_OF_BOUNDS.Models;

// CONCRETE STATE - the player can hear the still life nearby
public class WarningState : IStillLifeState
{
    public string Message => "You can hear something moving nearby.";
    public IStillLifeState Advance() => new PursuitState();
}
