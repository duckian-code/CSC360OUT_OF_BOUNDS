namespace CSC360OUT_OF_BOUNDS.Models;

public static class StillLifeFactory
{
    public static StillLife Create(StillLifeType type, string name, string description)
    {
        return type switch
        {
            StillLifeType.Aggressive => new AggressiveStillLife(name, description),
            StillLifeType.NonAggressive => new NonAggressiveStillLife(name, description),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown still-life type.")
        };
    }
}
