namespace CSC360OUT_OF_BOUNDS.Models;

public class Player : IItemUseTarget
{
    public Player(string name, int health = 100, int hunger = 0, int defence = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(health);
        ArgumentOutOfRangeException.ThrowIfNegative(hunger);
        ArgumentOutOfRangeException.ThrowIfNegative(defence);

        Name = name;
        Health = health;
        Hunger = hunger;
        Defence = defence;
    }

    public string Name { get; }
    public int Health { get; private set; }
    public int Hunger { get; private set; }
    public int Defence { get; private set; }
    public Room? CurrentRoom { get; internal set; }

    public void RestoreHunger(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        Hunger = Math.Max(0, Hunger - amount);
    }

    public void TakeDamage(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        int damageTaken = Math.Max(0, amount - Defence);
        Health = Math.Max(0, Health - damageTaken);
    }

    public void AddDefence(int amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
        Defence = checked(Defence + amount);
    }
}
