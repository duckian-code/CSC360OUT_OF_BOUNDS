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

        view.WriteStyled("Pirate Clark accosts you!", GameView.Bold + GameView.Red);
        view.WriteStyled("The aggressive still life sprints towards you, hobbling unsteadily with animalistic aggression!", GameView.Red);

        int? choice = view.ReadAction(new List<string>
        {
            "Attack Pirate Clark",
            "Run from Pirate Clark"
        });

        if (choice == 1)
        {
            int damage = player.Damage;
            player.SetDamage(1);

            if (damage > 5)
            {
                view.WriteStyled("Your attack leaves Pirate Clark stunned, and it disappears into the halls.", GameView.Green);
                gameState.MoveToWarning(2);
                return true;
            }

            view.WriteStyled("Your attack fails. Pirate Clark picks you up, bringing your head to his misshapen mouth.", GameView.Bold + GameView.Red);
            player.TakeDamage(player.Health + player.Defence);
            return true;
        }

        if (random.Next(0, 2) == 0)
        {
            view.WriteStyled("You escape from Pirate Clark.", GameView.Green);
            gameState.MoveToWarning(1);
            return true;
        }

        view.WriteStyled("You fail to escape. Pirate Clark picks you up, bringing your head to his misshapen mouth.", GameView.Bold + GameView.Red);
        player.TakeDamage(player.Health + player.Defence);
        return true;
    }
}
