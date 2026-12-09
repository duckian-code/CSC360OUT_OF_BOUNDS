using CSC360OUT_OF_BOUNDS.Models;
using CSC360OUT_OF_BOUNDS.Views;

namespace CSC360OUT_OF_BOUNDS.Controllers;

// GAMEPLAY LOOP FACADE
public class RoomEntry
{
    private readonly Player _player;
    private readonly GameView _view;
    private readonly Random _random;
    private readonly GameState _gameState;
    private readonly LinkedList<Room> _roomHistory = new();
    private LinkedListNode<Room>? _currentRoom;
    private bool _hasEscaped;

    // used only locally, stored here
    private enum RoomAction
    {
        Continue,
        ContinueExistingPath,
        FollowNewPath,
        Run,
        Hide,
        Backtrack,
        CheckExit,
        EnterExit,
        EquipItem
    }

    private readonly string[] _exitHints =
    {
        "There's a hole in the ground that looks like it may lead to a way out... but its risky",
        "There's a door labeled \"exit\" in front of you, but who knows if it really leads out",
        "A patch in the floor flashes with instability. Could it be an exit?"
    };

    public RoomEntry(Player player, GameView view)
    {
        _player = player;
        _view = view;
        _random = new Random();
        _gameState = new GameState();
    }

    public void EnterStarterRoom()
    {
        var room = RoomFactory.CreateStartingRoom();
        GenerateRoomDetails(room);
        Enter(room);
    }

    public void Enter(Room room)
    {
        _roomHistory.Clear();
        _currentRoom = _roomHistory.AddLast(room);
        _player.CurrentRoom = room;
        _hasEscaped = false;

        while (_player.Health > 0 && _currentRoom is not null && !_hasEscaped)
        {
            room = _currentRoom.Value;
            DisplayRoomDetails(room);

            bool leaveRoom = false;

            // gameplay within the room
            while (!leaveRoom && _player.Health > 0 && !_hasEscaped)
            {
                DisplayHealth();
                _view.WriteStyled(_gameState.StatusMessage, GameView.Bold);
                bool startedInPursuit = _gameState.InPursuit; // permits the pursuit state to be seen before the player is caught
                bool avoidedEncounter = false; // tracks resetting the state upon entering a room
                RoomAction? action = ReadAction(room, out Item? selectedItem);

                if (action is null)
                {
                    return;
                }

                switch (action)
                {
                    case RoomAction.Continue:
                        MoveToNewRoom();
                        _gameState.IncreaseAlertAndRoll(1);
                        leaveRoom = true;
                        break;
                    case RoomAction.ContinueExistingPath:
                        MoveToRoom(_currentRoom.Next!);
                        leaveRoom = true;
                        break;
                    case RoomAction.FollowNewPath:
                        FollowNewPath();
                        _gameState.IncreaseAlertAndRoll(1);
                        leaveRoom = true;
                        break;
                    case RoomAction.Run:
                        bool runSucceeded = RunForSafety(room);
                        MoveForwardOrCreateRoom();

                        // success - reduce by 1 .. failure, increase by 2
                        _gameState.IncreaseAlertAndRoll(runSucceeded ? -1 : 2);

                        if (startedInPursuit && runSucceeded)
                        {
                            _gameState.MoveToWarning(1);
                        }

                        leaveRoom = true;
                        break;
                    case RoomAction.Hide:
                        bool hideSucceeded = Hide(room);

                        if (startedInPursuit && hideSucceeded)
                        {
                            _gameState.MoveToWarning(1);
                        }

                        break;
                    case RoomAction.Backtrack:
                        MoveToRoom(_currentRoom.Previous!);
                        leaveRoom = true;
                        break;
                    case RoomAction.CheckExit:
                        CheckExit(room);
                        break;
                    case RoomAction.EnterExit:
                        leaveRoom = EnterExit(room);
                        avoidedEncounter = leaveRoom; // T if enter F if not
                        break;
                    case RoomAction.EquipItem:
                        EquipItem(room, selectedItem!);
                        break;
                }

                // accost player if they're in pursuit and did not avoid it
                if (startedInPursuit && !avoidedEncounter && _gameState.InPursuit && _player.Health > 0)
                {
                    if (!HandlePursuerEncounter())
                    {
                        return;
                    }
                }
            }
        }

        if (_player.Health <= 0 && !_hasEscaped)
        {
            DisplayGameOver();
        }
    }

    private void DisplayHealth()
    {
        // 6+ - green .. 3-5 - yellow .. 2-0 red
        string color = _player.Health > 5
            ? GameView.Green
            : _player.Health > 2
                ? GameView.Yellow
                : GameView.Red;

        _view.WriteStyled($"Health: {_player.Health}", GameView.Bold + color);
    }

    private void DisplayGameOver()
    {
        _view.WriteStyled("GAME OVER", GameView.Bold + GameView.Red);
        _view.WriteStyled("You ran out of health.", GameView.Red);
    }

    // determine available actions by app conditions
    private RoomAction? ReadAction(Room room, out Item? selectedItem)
    {
        var actions = new List<RoomAction>();
        var labels = new List<string>();
        var items = new List<Item?>();

        // local private function for managing the actions list - like usage in TS w/capstone
        void AddAction(RoomAction action, string label, Item? item = null)
        {
            actions.Add(action);
            labels.Add(label);
            items.Add(item);
        }

        if (_currentRoom?.Next is null) // at front of list - new room
        {
            AddAction(RoomAction.Continue, "Continue looking for an exit");
        }
        else // within the list - existing rooms or new rooms
        {
            AddAction(RoomAction.ContinueExistingPath, "Continue the way you came");
            AddAction(RoomAction.FollowNewPath, "Follow a new path");
        }

        // guaranteed actions - running and hiding can be done anywhere
        AddAction(RoomAction.Run, "Run for safety");
        AddAction(RoomAction.Hide, "Hide");

        foreach (Item item in room.Items)
        {
            if (item is Weapon weapon)
            {
                string comparison = CompareStat(weapon.Damage, _player.Damage);
                AddAction(RoomAction.EquipItem, $"Equip {weapon.Name} (Attack: {weapon.Damage}, {comparison})", weapon);
            }
            else if (item is Wearable wearable)
            {
                string comparison = CompareStat(wearable.Defence, _player.Defence);
                AddAction(RoomAction.EquipItem, $"Equip {wearable.Name} (Defense: {wearable.Defence}, {comparison})", wearable);
            }
        }

        // can backtrack as long as you're not at the start of the list
        if (_currentRoom?.Previous is not null)
        {
            AddAction(RoomAction.Backtrack, "Backtrack to prior room");
        }

        // can check exit if it has an exit and exit has not been checked
        if (room.HasExit && !room.HasCheckedExit)
        {
            AddAction(RoomAction.CheckExit, "Check if the exit is real");
        }

        // can always enter an exit if it exists
        if (room.HasExit)
        {
            AddAction(RoomAction.EnterExit, "Enter the exit");
        }

        int? choice = _view.ReadAction(labels);
        selectedItem = choice is null ? null : items[choice.Value - 1];
        return choice is null ? null : actions[choice.Value - 1];
    }

    private string CompareStat(int itemStat, int currentStat)
    {
        if (itemStat > currentStat)
        {
            return "better";
        }

        if (itemStat < currentStat)
        {
            return "worse";
        }

        return "equal";
    }

    private void EquipItem(Room room, Item item)
    {
        item.Use(_player);
        room.Items.Remove(item);
        _view.WriteStyled($"You equip the {item.Name}.", GameView.Green);
    }

    private void MoveToNewRoom()
    {
        LinkedListNode<Room> newRoom = _roomHistory.AddLast(CreateRandomRoom());
        MoveToRoom(newRoom);
    }

    private void MoveForwardOrCreateRoom()
    {
        if (_currentRoom?.Next is not null)
        {
            MoveToRoom(_currentRoom.Next);
            return;
        }

        MoveToNewRoom();
    }

    private void FollowNewPath()
    {
        while (_currentRoom?.Next is not null)
        {
            _roomHistory.Remove(_currentRoom.Next);
        }

        MoveToNewRoom();
    }

    private void MoveToRoom(LinkedListNode<Room> roomNode)
    {
        _currentRoom = roomNode;
        _player.CurrentRoom = roomNode.Value;
    }

    private Room CreateRandomRoom()
    {
        Room room = RoomFactory.CreateRandomRoom();
        GenerateRoomDetails(room);
        return room;
    }

    private void GenerateRoomDetails(Room room)
    {
        room.HideScore = _random.Next(0, 10);
        room.RunScore = _random.Next(0, 10);
        room.HasRealExit = _random.Next(1, 16) == 1; // 1/15 chance of being real
        room.HasFalseExit = false;

        if (!room.HasRealExit)
        {
            room.HasFalseExit = _random.Next(1, 6) == 1; // 1/5 chance to have false exit
        }

        if (room.HasExit)
        {
            room.ExitHint = _exitHints[_random.Next(0, _exitHints.Length)]; // randomly select an exit hint
        }
    }

    private void DisplayRoomDetails(Room room)
    {
        _view.DisplayRoom(room);
        _view.WriteStyled(GetHideDescription(room.HideScore));
        _view.WriteStyled(GetRunDescription(room.RunScore));

        if (room.ExitHint is not null)
        {
            _view.WriteStyled(room.ExitHint, GameView.Yellow);
        }
    }

    private string GetHideDescription(int score)
    {
        if (score == 0)
        {
            return "The room is completely empty. There is nowhere to hide";
        }

        if (score <= 4)
        {
            return "There's a simple piece of furniture across the room. It's unlikely to hide you, but its better than nothing.";
        }

        if (score <= 7)
        {
            return "A few piles of objects litter the room, as well as a cubby or two you could hide in. This isn't a bad place to hide.";
        }

        return "There are several cubbies and crawl spaces, as well as a few large piles of furniture. This would be a perfect room to hide in.";
    }

    private string GetRunDescription(int score)
    {
        if (score == 0)
        {
            return "The floor is full of holes dropping below. The floor is impossible to run on safely.";
        }

        if (score <= 2)
        {
            return "The floor is uneven and difficult to navigate. Running would be very difficult";
        }

        if (score <= 6)
        {
            return "The floor is uneven, but not too much so. You could feasibly make it through if you ran.";
        }

        return "The floor is grippy and even, making it perfect for running on.";
    }

    private bool ActionSucceeds(int score)
    {
        int actionRoll = _random.Next(0, 10);
        return actionRoll < score;
    }

    private bool RunForSafety(Room room)
    {
        bool succeeded = ActionSucceeds(room.RunScore);
        _view.WriteStyled(
            succeeded ? "You successfully run to safety." : "You fail to run safely.",
            succeeded ? GameView.Green : GameView.Red);

        if (!succeeded && room.RunScore <= 2) // running on risky terrain does damage
        {
            int damage = _random.Next(0, 4);
            _player.TakeDamage(damage);
            _view.WriteStyled($"You injure yourself running! You take {damage} damage.", GameView.Bold + GameView.Red);
        } else if (!succeeded && room.RunScore <= 6) // running on non-excellent terrain can do damage
        {
            int damage = _random.Next(0, 2);
            _player.TakeDamage(damage);
            if (damage == 0)
            {
                _view.WriteStyled("You catch yourself before injuring yourself. You take no damage.", GameView.Green);
            }
            else
            {
                _view.WriteStyled($"You injure yourself running! You take {damage} damage.", GameView.Bold + GameView.Red);
            }
        }

        return succeeded;
    }

    private bool Hide(Room room)
    {
        bool succeeded = ActionSucceeds(room.HideScore);
        _view.WriteStyled(
            succeeded ? "You successfully hide." : "You fail to find a safe hiding place.",
            succeeded ? GameView.Green : GameView.Red);
        return succeeded;
    }

    private bool HandlePursuerEncounter()
    {
        _view.WriteStyled("The aggressive still life accosts you!", GameView.Bold + GameView.Red);
        
        // you got two options, attack or run :)
        int? choice = _view.ReadAction(new List<string>
        {
            "Attack the still life",
            "Run from the still life"
        });

        if (choice == 1)
        {
            int damage = _player.Damage;
            _player.SetDamage(1); // reset player damage - item breaks

            if (damage > 5)
            {
                _view.WriteStyled("Your attack leaves the still life stunned, and it disappears into the halls.", GameView.Green);
                _gameState.MoveToWarning(2);
                return true;
            }

            _view.WriteStyled("Your attack fails. The still life catches you.", GameView.Bold + GameView.Red);
            _player.TakeDamage(_player.Health + _player.Defence);
            return true;
        }

        // TODO: evaluate escape chance (difficulty testing)
        if (_random.Next(0, 2) == 0)
        {
            _view.WriteStyled("You escape from the still life.", GameView.Green);
            _gameState.MoveToWarning(1);
            return true;
        }

        _view.WriteStyled("You fail to escape. The still life catches you.", GameView.Bold + GameView.Red);
        _player.TakeDamage(_player.Health + _player.Defence);
        return true;
    }

    private void CheckExit(Room room)
    {
        room.HasCheckedExit = true;
        bool canIdentifyExit = _random.Next(1, 4) == 1; // 1/3 chance to succeed

        if (!canIdentifyExit)
        {
            _view.WriteStyled("You can't tell whether the exit is real.", GameView.Yellow);
            return;
        }

        _view.WriteStyled(
            room.HasRealExit ? "The exit appears to be real." : "The exit appears to be fake.",
            room.HasRealExit ? GameView.Green : GameView.Red);
    }

    private bool EnterExit(Room room)
    {
        if (room.HasRealExit)
        {
            _view.WriteStyled(
                "You exit through the wall and return to the hallway where you started.",
                GameView.Cyan);
            _view.WriteStyled("Congratulations! You escaped! Try not to end up here again. Not everyone gets so lucky.", GameView.Bold + GameView.Green);
            _hasEscaped = true;
            return true;
        }

        if (!room.HasFalseExit)
        {
            return false;
        }

        _view.WriteStyled("You are dropped into a place you have never seen before.", GameView.Yellow);

        _gameState.Reset();

        int damage = _random.Next(0, 4);
        _player.TakeDamage(damage);
        _view.WriteStyled($"You take {damage} damage.", GameView.Bold + GameView.Red);

        _roomHistory.Clear();
        _currentRoom = _roomHistory.AddLast(CreateRandomRoom());
        _player.CurrentRoom = _currentRoom.Value;
        return true;
    }
}
