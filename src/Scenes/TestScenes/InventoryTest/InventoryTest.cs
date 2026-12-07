using Godot;

public partial class InventoryTest : Node2D
{
    private const string BackpackPath = "res://src/Resources/Items/basic_backpack.tres";
    private const string ShirtPath = "res://src/Resources/Items/basic_shirt.tres";
    private const string SteakPath = "res://src/Resources/Items/steak.tres";

    public override void _Ready()
    {
        ItemData backpackData = GD.Load<ItemData>(BackpackPath);
        ItemData shirtData = GD.Load<ItemData>(ShirtPath);
        ItemData steakData = GD.Load<ItemData>(SteakPath);

        ItemInstance backpack = new ItemInstance(backpackData);
        ItemInstance shirt = new ItemInstance(shirtData);
        ItemInstance steak = new ItemInstance(steakData);

        EquipmentComponent equipment = new EquipmentComponent();
        InventoryComponent inventory = new InventoryComponent(equipment);

        inventory.BaseStorage.AddItem(backpack, new Vector2I(0, 0));
        inventory.BaseStorage.AddItem(shirt, new Vector2I(2, 0));

        GD.Print("Initial storage count: ", inventory.AccessibleStorage.Count);

        inventory.EquipItem(ItemData.EquipmentSlot.Backpack, backpack);
        inventory.EquipItem(ItemData.EquipmentSlot.Shirt, shirt);

        GD.Print("Storage count after equipping: ", inventory.AccessibleStorage.Count);

        foreach (StorageContainer container in inventory.AccessibleStorage)
        {
            GD.Print("Storage Dimension: ", container.Columns, "x", container.Rows);
        }

        // Add steak to backpack
        backpack.Container.AddItem(steak, new Vector2I(0, 0));

        GD.Print("Backpack contents before drop: ", backpack.Container.Items.Count);

        // Drop backpack
        bool dropped = inventory.DropItem(backpack, this, new Vector2(100, 100));

        GD.Print("Drop successful: ", dropped);

        WorldItem worldItem = GetChild<WorldItem>(GetChildCount() - 1);

        GD.Print("Dropped item is backpack: ", worldItem.Item == backpack);
        GD.Print("Backpack contents after drop: ", worldItem.Item.Container.Items.Count);

        // Pick backpack back up
        bool pickedUp = inventory.PickUpItem(worldItem, new Vector2I(0, 0));

        GD.Print("Pickup successful: ", pickedUp);

        GD.Print("Backpack contents after pickup: ", backpack.Container.Items.Count);

        // Print actual contents
        foreach (ItemInstance item in backpack.Container.Items)
        {
            GD.Print("Backpack contains: ", item.Data.ItemName);
        }

        GD.Print("Final storage count: ", inventory.BaseStorage.Items.Count);
    }
}