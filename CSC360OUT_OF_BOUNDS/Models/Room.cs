namespace CSC360OUT_OF_BOUNDS.Models;

public class Room
{
    public Room(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public string Name { get; }
    public string Description { get; }
    public List<Item> Items { get; } = new();
    public List<StillLife> StillLifes { get; } = new();
    public int HideScore { get; internal set; }
    public int RunScore { get; internal set; }
    public bool HasRealExit { get; internal set; }
    public bool HasFalseExit { get; internal set; }
    public bool HasExit => HasRealExit || HasFalseExit;
    public bool HasCheckedExit { get; internal set; }
    public string? ExitHint { get; internal set; }
}
