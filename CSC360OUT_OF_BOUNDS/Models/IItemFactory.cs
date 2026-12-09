namespace CSC360OUT_OF_BOUNDS.Models;

public interface IItemFactory
{
    // OLD IMPL THAT DIDN'T HAVE INTERFACE/ABSTRACT FACTORY
    // public static FoodItem CreateFood(string name, string description, int hunger)
    // {
    //     return new FoodItem(name, description, hunger);
    // }
    //
    // public static Wearable CreateWearable(string name, string description, int defense)
    // {
    //     return new Wearable(name, description, defense);
    // }
    //
    // public static Weapon CreateWeapon(string name, string description, int damage)
    // {
    //     return new Weapon(name, description, damage);
    // }
    public abstract Item Create(string name, string description, int value);
}
