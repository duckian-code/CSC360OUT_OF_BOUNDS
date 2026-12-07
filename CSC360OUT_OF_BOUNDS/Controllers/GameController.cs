using CSC360OUT_OF_BOUNDS.Models;
using CSC360OUT_OF_BOUNDS.Views;

namespace CSC360OUT_OF_BOUNDS.Controllers;

public class GameController
{
    private readonly GameView _view;

    public GameController(GameView view)
    {
        _view = view;
    }

    public Player? CurrentPlayer { get; private set; }
    public Room? CurrentRoom { get; private set; }

    public void NewGame()
    {
        string name;

        do {
            name = _view.ReadPlayerName();
            if (name is null)
            {
                return;
            }
        } while (string.IsNullOrWhiteSpace(name));

        var player = new Player(name.Trim());
        _view.ShowIntroduction(player);

        var room = RoomFactory.CreateStartingRoom();
        CurrentPlayer = player;
        CurrentRoom = room;
        _view.ShowRoom(room);
    }
}
