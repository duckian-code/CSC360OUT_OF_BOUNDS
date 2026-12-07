namespace CSC360OUT_OF_BOUNDS.Models;

public static class RoomFactory
{
    public static Room CreateStartingRoom()
    {
        var room = new Room("Level 0", "Fluorescent lights hum above yellow wallpaper and damp carpet.");

        room.Items.Add(ItemFactory.Create(ItemType.Food, "Almond water", "A sealed bottle of almond water.", 5));
        room.Items.Add(new Weapon("Steel pipe", "A short length of steel pipe.", 7));
        room.Items.Add(ItemFactory.Create(ItemType.Wearable, "Padded jacket", "A worn jacket with thick padding.", 3));

        return room;
    }
}
