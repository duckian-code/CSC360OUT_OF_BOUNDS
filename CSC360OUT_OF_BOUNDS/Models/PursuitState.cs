using CSC360OUT_OF_BOUNDS.Views;

namespace CSC360OUT_OF_BOUNDS.Models;

// CONCRETE STATE - the still life is actively chasing the player
public class PursuitState : IStillLifeState
{
    public string Message => "Something is chasing you!";
    public IStillLifeState Advance() => this;

    public void HandleSuccessfulEscape(GameState gameState)
    {
        gameState.MoveToWarning(1);
    }

    public bool HandleEncounter(GameState gameState, Player player, GameView view)
    {
        Random random = new Random();
        
        if (!gameState.InPursuit)
        {
            return true;
        }

        view.WriteStyled("The aggressive still life accosts you!", GameView.Bold + GameView.Red);

        int? choice = view.ReadAction(new List<string>
        {
            "Attack the still life",
            "Run from the still life"
        });

        if (choice == 1)
        {
            int damage = player.Damage;
            player.SetDamage(1);

            if (damage > 5)
            {
                view.WriteStyled("Your attack leaves the still life stunned, and it disappears into the halls.", GameView.Green);
                gameState.MoveToWarning(2);
                return true;
            }

            view.WriteStyled("Your attack fails. The still life catches you.", GameView.Bold + GameView.Red);
            player.TakeDamage(player.Health + player.Defence);
            return true;
        }

        if (random.Next(0, 2) == 0)
        {
            view.WriteStyled("You escape from the still life.", GameView.Green);
            gameState.MoveToWarning(1);
            return true;
        }

        view.WriteStyled("You fail to escape. The still life catches you.", GameView.Bold + GameView.Red);
        player.TakeDamage(player.Health + player.Defence);
        return true;
    }
}
