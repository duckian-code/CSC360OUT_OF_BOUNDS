namespace CSC360OUT_OF_BOUNDS.Models;

public class Player : IItemUseTarget
{
    public Player(string name, int health = 10, int hunger = 0, int defence = 0, int damage = 1)
    {
        Name = name;
        Health = health;
        Hunger = hunger;
        Defence = defence;
        Damage = damage;
    }

    public string Name { get; }
    public int Health { get; private set; }
    public int Hunger { get; private set; }
    public int Defence { get; private set; }
    public int Damage { get; private set; }
    public Room? CurrentRoom { get; internal set; }

    public void RestoreHunger(int amount)
    {
        Hunger = Math.Max(0, Hunger - amount);
    }

    public void TakeDamage(int amount)
    {
        int absorbedDamage = Math.Min(Defence, amount);
        Defence -= absorbedDamage;
        Health = Math.Max(0, Health - (amount - absorbedDamage));
    }

    public void SetDamage(int amount)
    {
        Damage = amount;
    }

    public void SetDefence(int amount)
    {
        Defence = amount;
    }
}
