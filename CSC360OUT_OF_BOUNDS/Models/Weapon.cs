namespace CSC360OUT_OF_BOUNDS.Models;

public sealed class Weapon : Item
{
    public Weapon(string name, string description, int damage) : base(name, description)
    {
        Damage = damage;
    }

    public int Damage { get; }

    public override void Use(IItemUseTarget target) => target.TakeDamage(Damage);
}
