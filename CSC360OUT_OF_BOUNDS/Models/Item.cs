namespace CSC360OUT_OF_BOUNDS.Models;

public abstract class Item
{
    protected Item(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public string Name { get; }
    public string Description { get; }

    public abstract void Use(IItemUseTarget target);
}
