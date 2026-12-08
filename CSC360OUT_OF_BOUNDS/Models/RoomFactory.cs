namespace CSC360OUT_OF_BOUNDS.Models;

public static class RoomFactory
{
    private static Item[] _foodItems = new FoodItem[3];
    private static Item[] _weapons = new Weapon[3];
    private static Item[] _wearables = new Wearable[3];
    private static StillLife[] _stillLifes = new StillLife[2];

    public static Room CreateStartingRoom()
    {
        // populate starter lists
        _foodItems[0] = ItemFactory.Create(ItemType.Food, "Almond water", "A sealed bottle of almond water.", 5);
        _foodItems[1] = ItemFactory.Create(ItemType.Food, "Still-Life Guts", "Dropped remains from a still life.", 3);
        _foodItems[2] = ItemFactory.Create(ItemType.Food, "Cereal", "An old box of cereal. It's apparently from the 90s.", 7);

        _weapons[0] = ItemFactory.Create(ItemType.Weapon, "Steel pipe", "A short length of steel pipe.", 7);
        _weapons[1] = ItemFactory.Create(ItemType.Weapon, "Knife", "A rusty knife.", 5);
        _weapons[2] = ItemFactory.Create(ItemType.Weapon, "Crowbar", "A heavy crowbar.", 10);

        _wearables[0] = ItemFactory.Create(ItemType.Wearable, "Padded jacket", "A worn jacket with thick padding.", 3);
        _wearables[1] = ItemFactory.Create(ItemType.Wearable, "Gloves", "A pair of leather gloves.", 2);
        _wearables[2] = ItemFactory.Create(ItemType.Wearable, "Bandana", "A colorful bandana.", 1);

        _stillLifes[0] = StillLifeFactory.Create(StillLifeType.Aggressive, "Still-Life Guts", "Dropped remains from a still life.");

        // create starting room
        var room = new Room("Level 0", "Fluorescent lights hum above yellow wallpaper and damp carpet.");

        room.Items.Add(ItemFactory.Create(ItemType.Food, "Almond water", "A sealed bottle of almond water.", 5));
        room.Items.Add(new Weapon("Steel pipe", "A short length of steel pipe.", 7));
        room.Items.Add(ItemFactory.Create(ItemType.Wearable, "Padded jacket", "A worn jacket with thick padding.", 3));

        return room;
    }

    public static Room CreateRandomRoom()
    {
        var room = new Room("Level 0", "Fluorescent lights hum above yellow wallpaper and damp carpet.");

        Random rand = new Random();
        // 1/5 chance to have a food item in it
        if (rand.Next(0, 5) == 1)
        {
            Item food = _foodItems[rand.Next(0, 3)];

            room.Items.Add(food);
        }

        // 1/7 chance to have a weapon
        if (rand.Next(0, 7) == 1)
        {
            Item weapon = _weapons[rand.Next(0, 3)];

            room.Items.Add(weapon);
        }

        // 1/10 chance to have armor
        if (rand.Next(0, 10) == 1)
        {
            Item armor = _wearables[rand.Next(0, 3)];

            room.Items.Add(armor);
        }

        // 1/10 chance to have a still life
        if (rand.Next(0, 10) == 1)
        {
            StillLife stillLife = _stillLifes[rand.Next(0, 2)];

            room.StillLifes.Add(stillLife);
        }

        return room;
    }
}
