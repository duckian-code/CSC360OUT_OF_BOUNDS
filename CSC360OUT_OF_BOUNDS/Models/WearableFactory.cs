namespace CSC360OUT_OF_BOUNDS.Models;

public class WearableFactory : IItemFactory
{
    public Item Create(string name, string description, int defense)
    {
        return new Wearable(name, description, defense);
    }
}