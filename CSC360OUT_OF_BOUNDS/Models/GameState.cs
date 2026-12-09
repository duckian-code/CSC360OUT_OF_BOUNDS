namespace CSC360OUT_OF_BOUNDS.Models;

// CONTEXT - tracks the current state and alert level
public class GameState
{
    private readonly Random _random;

    public GameState()
    {
        _random = new Random();
        AlertLevel = -3; // start the game off slower - three free rooms at game start before Clark starts hunting you
    }

    public int AlertLevel { get; private set; }
    public IStillLifeState CurrentState { get; private set; } = new SafeState();
    public string StatusMessage => CurrentState.Message;
    public bool InPursuit => CurrentState is PursuitState;

    public void IncreaseAlertAndRoll(int amount)
    {
        AlertLevel += amount;
        int advancementChance = Math.Min(AlertLevel, 10);

        if (_random.Next(10) < advancementChance)
        {
            CurrentState = CurrentState.Advance();
        }
    }

    public void MoveToWarning(int alertReduction)
    {
        CurrentState = new WarningState();
        AlertLevel = Math.Max(0, AlertLevel - alertReduction);
    }

    public void Reset()
    {
        CurrentState = new SafeState();
        AlertLevel = 0;
    }
}
