using CSC360OUT_OF_BOUNDS.Views;

namespace CSC360OUT_OF_BOUNDS.Models;

// CONCRETE STATE - nothing is currently near the player
public class SafeState : IStillLifeState
{
    public string Message => "There is nothing nearby.";
    public IStillLifeState Advance() => new WarningState();
    public void HandleSuccessfulEscape(GameState gameState) { } // unimplemented because it only matters at Pursuit state
    public bool HandleEncounter(GameState gameState, Player player, GameView view) => true;
}
