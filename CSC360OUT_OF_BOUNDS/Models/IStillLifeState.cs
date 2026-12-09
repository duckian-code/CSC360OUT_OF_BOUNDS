using CSC360OUT_OF_BOUNDS.Views;

namespace CSC360OUT_OF_BOUNDS.Models;

// STATE INTERFACE - defines the behavior shared by every still life state
public interface IStillLifeState
{
    string Message { get; }
    IStillLifeState Advance();
    void HandleSuccessfulEscape(GameState gameState);
    bool HandleEncounter(GameState gameState, Player player, GameView view);
}
