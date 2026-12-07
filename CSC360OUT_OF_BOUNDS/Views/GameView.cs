using CSC360OUT_OF_BOUNDS.Models;

namespace CSC360OUT_OF_BOUNDS.Views;

public class GameView
{
    private readonly TextReader _input;
    private readonly TextWriter _output;

    public GameView(TextReader input, TextWriter output)
    {
        _input = input;
        _output = output;
    }

    public string? ReadPlayerName()
    {
        _output.WriteLine("Enter your name:");
        return _input.ReadLine();
    }

    public void DisplayIntro(Player player)
    {
        // TODO: more robust introduction
        _output.WriteLine();
        _output.WriteLine($"You remember your name, {player.Name}, and the floor giving way beneath you.");
        _output.WriteLine("When you open your eyes, the hallway you fell from is gone.");
    }

    // TODO: Room ASCII art???? Maybe room shape for displaying map
    public void DisplayRoom(Room room)
    {
        _output.WriteLine();
        _output.WriteLine(room.Name);
        _output.WriteLine(room.Description);

        foreach (var item in room.Items)
        {
            _output.WriteLine($"- {item.Name} — {item.Description}");
        }
    }
}
