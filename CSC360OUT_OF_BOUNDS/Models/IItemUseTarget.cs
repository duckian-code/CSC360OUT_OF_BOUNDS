namespace CSC360OUT_OF_BOUNDS.Models;

// INTERFACE TO DEFINE TARGET FOR ITEMS
public interface IItemUseTarget
{
    void RestoreHunger(int amount);
    void TakeDamage(int amount);
    void SetDamage(int amount);
    void SetDefence(int amount);
}
