namespace CSC360OUT_OF_BOUNDS.Models;

public abstract class StillLife
{
    protected StillLife(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public string Name { get; }
    public string Description { get; }
    public List<Item> Loot { get; } = new();
}
