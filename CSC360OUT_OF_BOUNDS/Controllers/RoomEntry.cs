using CSC360OUT_OF_BOUNDS.Models;
using CSC360OUT_OF_BOUNDS.Views;

namespace CSC360OUT_OF_BOUNDS.Controllers;

// GAMEPLAY LOOP FACADE
public class RoomEntry
{
    private readonly Player _player;
    private readonly GameView _view;

    public RoomEntry(Player player, GameView view)
    {
        _player = player;
        _view = view;
    }

    public void EnterStarterRoom()
    {
        var room = RoomFactory.CreateStartingRoom();

        _player.CurrentRoom = room;
        _view.DisplayRoom(room);
    }

    // handle room entry logic
    public void Enter(Room? room)
    {
        _player.CurrentRoom = room;
        _view.DisplayRoom(room);

        switch (_view.ReadDirection())
        {
            // TODO: add map tracking logic
            case 1:
                Enter(RoomFactory.CreateRandomRoom());
                break;
            case 2:
                Enter(RoomFactory.CreateRandomRoom());
                break;
            case 3:
                Enter(RoomFactory.CreateRandomRoom());
                break;
            case 4:
                Enter(RoomFactory.CreateRandomRoom());
                break;
        }
    }
}
