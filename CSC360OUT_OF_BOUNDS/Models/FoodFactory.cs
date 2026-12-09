namespace CSC360OUT_OF_BOUNDS.Models;

public class FoodFactory : IItemFactory
{
    public Item Create(string name, string description, int hunger)
    {
        return new FoodItem(name, description, hunger);
    }
}