namespace CSC360OUT_OF_BOUNDS.Models;

public static class ItemFactory
{
    public static Item Create(ItemType type, string name, string description, int value)
    {
        return type switch
        {
            ItemType.Food => new FoodItem(name, description, value),
            ItemType.Wearable => new Wearable(name, description, value),
            ItemType.Weapon => new Weapon(name, description, value),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown item type.")
        };
    }
}
