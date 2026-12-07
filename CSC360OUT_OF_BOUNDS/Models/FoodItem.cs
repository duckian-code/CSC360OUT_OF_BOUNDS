namespace CSC360OUT_OF_BOUNDS.Models;

public class FoodItem : Item
{
    public FoodItem(string name, string description, int nutritionalValue) : base(name, description)
    {
        NutritionalValue = nutritionalValue;
    }

    public int NutritionalValue { get; }

    public override void Use(IItemUseTarget target) => target.RestoreHunger(NutritionalValue);
}
