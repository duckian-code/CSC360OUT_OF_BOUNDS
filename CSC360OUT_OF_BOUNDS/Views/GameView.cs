using CSC360OUT_OF_BOUNDS.Models;

namespace CSC360OUT_OF_BOUNDS.Views;

public class GameView
{
    public const string Reset = "\u001b[0m";
    public const string Bold = "\u001b[1m";
    public const string Red = "\u001b[31m";
    public const string Green = "\u001b[32m";
    public const string Yellow = "\u001b[33m";
    public const string Cyan = "\u001b[36m";

    private readonly TextReader _input;
    private readonly TextWriter _output;

    // passed in reader/writer is from another project, where I got a strange I/O error using reusable ones
    public GameView(TextReader input, TextWriter output)
    {
        _input = input;
        _output = output;
    }

    public string? ReadPlayerName()
    {
        WriteStyled("Enter your name:", Bold);
        return _input.ReadLine();
    }

    public void DisplayIntro(Player player)
    {
        // TODO: more robust introduction
        WriteStyled("");
        WriteStyled($"You remember your name, {player.Name}, and the floor giving way beneath you.");
        WriteStyled("When you open your eyes, the hallway you fell from is gone.");
    }

    // TODO: Room ASCII art???? Maybe room shape for displaying map
    public void DisplayRoom(Room room)
    {
        WriteStyled("");
        WriteStyled(room.Name, Bold + Cyan);
        WriteStyled(room.Description);

        foreach (var item in room.Items)
        {
            WriteStyled($"- {item.Name} — {item.Description}", Yellow);
        }
    }

    public int? ReadAction(List<string> actions)
    {
        while (true)
        {
            WriteStyled("");
            WriteStyled("What would you like to do?", Bold);

            for (int index = 0; index < actions.Count; index++)
            {
                WriteStyled($"{index + 1}. {actions[index]}", Cyan);
            }

            string? input = _input.ReadLine();

            if (input is null)
            {
                return null;
            }

            int choice;

            try
            {
                choice = int.Parse(input);
            }
            catch (FormatException)
            {
                continue;
            }
            catch (OverflowException)
            {
                continue;
            }

            if (choice >= 1 && choice <= actions.Count)
            {
                return choice;
            }
        }
    }

    // Cyan: rooms/actions, green: success, red: failure/damage, yellow: hints/items, bold: prompts/important events.
    public void WriteStyled(string text, string style = "")
    {
        if (!string.IsNullOrEmpty(style))
        {
            _output.WriteLine($"{style}{text}{Reset}");
            return;
        }

        _output.WriteLine(text);
    }
}
