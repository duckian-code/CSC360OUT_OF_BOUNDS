namespace CSC360OUT_OF_BOUNDS.Models;

public class Wearable : Item
{
    public Wearable(string name, string description, int defence) : base(name, description)
    {
        Defence = defence;
    }

    public int Defence { get; }

    public override void Use(IItemUseTarget target) => target.AddDefence(Defence);
}
