using CSC360OUT_OF_BOUNDS.Views;

namespace CSC360OUT_OF_BOUNDS.Models;

// CONCRETE STATE - the player can hear the still life nearby
public class WarningState : IStillLifeState
{
    public string Message => "You can hear something moving nearby.";
    public IStillLifeState Advance() => new PursuitState();
    public void HandleSuccessfulEscape(GameState gameState) { } // unimplemented because it only matters at Pursuit state
    public bool HandleEncounter(GameState gameState, Player player, GameView view) => true;
}
