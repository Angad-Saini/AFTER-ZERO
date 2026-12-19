
using System.Collections.Generic;
using Godot;

public partial class InventoryComponent
{
    public StorageContainer BaseStorage { get; }
    public EquipmentComponent Equipment { get; }

    private readonly List<StorageContainer> accessibleStorage = new();
    public IReadOnlyList<StorageContainer> AccessibleStorage => accessibleStorage;

    public void RefreshAccessibleStorage()
    {
        accessibleStorage.Clear();
        accessibleStorage.Add(BaseStorage);

        foreach (ItemInstance equippedItem in Equipment.EquippedItems.Values)
        {
            if (equippedItem == null) continue;

            if (equippedItem.Container != null)
                accessibleStorage.Add(equippedItem.Container);
        }
    }

    public bool EquipItem(ItemData.EquipmentSlot slot, ItemInstance item)
    {
        bool success = Equipment.EquipItem(slot, item, BaseStorage);

        if (success)
            RefreshAccessibleStorage();

        return success;
    }

    public bool UnEquipItem(ItemData.EquipmentSlot slot, ItemInstance item, Vector2I position)
    {
        bool success = Equipment.UnEquipItem(slot, item, BaseStorage, position);

        if (success)
            RefreshAccessibleStorage();

        return success;
    }

	public bool PickUpItem(WorldItem worldItem, Vector2I position)
	{
		if (worldItem == null || worldItem.Item == null)
			return false;

		ItemInstance item = worldItem.Item;

		if (!BaseStorage.AddItem(item, position))
			return false;

		worldItem.GetParent().RemoveChild(worldItem);
		worldItem.QueueFree();

		RefreshAccessibleStorage();

		return true;
	}

	public bool DropItem(ItemInstance item, Node world, Vector2 position)
    {
        if (item == null || world == null)
            return false;

        PackedScene worldItemScene = GD.Load<PackedScene>(
            "res://src/Scenes/Items/WorldItem/world_item.tscn"
        );

        if (worldItemScene == null)
            return false;

        WorldItem worldItem = worldItemScene.Instantiate<WorldItem>();

        if (worldItem == null)
            return false;

        worldItem.Initialize(item);

        bool wasEquipped = false;

        foreach (var pair in Equipment.EquippedItems)
        {
            if (pair.Value == item)
            {
                if (!Equipment.RemoveEquippedItem(pair.Key, item))
                {
                    worldItem.Free();
                    return false;
                }

                wasEquipped = true;
                break;
            }
        }

        if (!wasEquipped && !BaseStorage.RemoveItem(item))
        {
            worldItem.Free();
            return false;
        }

        world.AddChild(worldItem);
        worldItem.GlobalPosition = position;

        RefreshAccessibleStorage();

        return true;
    }


    public bool DropItem(ItemInstance item, StorageContainer source, Node world, Vector2 position)
    {
        if (item == null || source == null || world == null)
            return false;

        PackedScene worldItemScene = GD.Load<PackedScene>("res://src/Scenes/Items/WorldItem/world_item.tscn");
        if (worldItemScene == null)
            return false;

        WorldItem worldItem = worldItemScene.Instantiate<WorldItem>();
        if (worldItem == null)
            return false;

        worldItem.Initialize(item);
        if (!source.RemoveItem(item))
        {
            worldItem.Free();
            return false;
        }

        world.AddChild(worldItem);
        worldItem.GlobalPosition = position;
        RefreshAccessibleStorage();
        return true;
    }

    public InventoryComponent(EquipmentComponent equipComponent)
    {
        BaseStorage = new StorageContainer(6, 4);
        Equipment = equipComponent;

        RefreshAccessibleStorage();
    }
}
