namespace CSC360OUT_OF_BOUNDS.Models;

public class WeaponFactory : IItemFactory
{
    public Item Create(string name, string description, int damage)
    {
        return new Weapon(name, description, damage);
    }
}