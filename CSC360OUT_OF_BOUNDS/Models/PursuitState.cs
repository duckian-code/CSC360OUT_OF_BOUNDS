namespace CSC360OUT_OF_BOUNDS.Models;

// CONCRETE STATE - the still life is actively chasing the player
public class PursuitState : IStillLifeState
{
    public string Message => "Something is chasing you!";
    public IStillLifeState Advance() => this;
}
