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
}
