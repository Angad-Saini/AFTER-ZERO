using System.Collections.Generic;
using Godot;

public partial class EquipmentComponent
{
	private Dictionary<ItemData.EquipmentSlot, ItemInstance> equippedItems = new();
	public IReadOnlyDictionary<ItemData.EquipmentSlot, ItemInstance> EquippedItems => equippedItems;

	public bool EquipItem(ItemData.EquipmentSlot slot, ItemInstance item, StorageContainer inventory)
	{
		
		if (item == null || item.Data == null )
		{
			return false;
		}

		if (inventory == null)
		{
			return false;
		}

		if (!equippedItems.ContainsKey(slot))
		{
			return false;
		}		

		if (item.Data.ItemCategory != ItemData.Category.Equipment)
		{
			return false;
		}

		if (item.Data.EquipSlot != slot)
		{
			return false;
		}

		if (!equippedItems.TryGetValue(slot, out var value) || value != null)
		{
			return false;
		}

		if (!inventory.RemoveItem(item))
		{
			return false;
		}

		equippedItems[slot] = item;
		return true;

	}

	public bool UnEquipItem(ItemData.EquipmentSlot slot, ItemInstance item, StorageContainer destination, Vector2I position)
	{
		if (item == null || item.Data == null)
		{
			return false;
		}

		if (destination == null)
		{
			return false;
		}
 
		if (!equippedItems.TryGetValue(slot, out var value) || value != item)
		{
			return false;
		}

		if (!destination.CanPlaceItem(item, position))
		{
			return false;
		}

		if (!destination.AddItem(item, position))
		{
			return false;
		}

		equippedItems[slot] = null;
		return true;
	}


	public bool RemoveEquippedItem(ItemData.EquipmentSlot slot, ItemInstance item)
	{
		if (item == null)
			return false;

		if (!equippedItems.TryGetValue(slot, out ItemInstance equippedItem))
			return false;

		if (equippedItem != item)
			return false;

		equippedItems[slot] = null;
		return true;
	}

	public EquipmentComponent()
	{
		equippedItems.Add(ItemData.EquipmentSlot.Headwear, null);
		equippedItems.Add(ItemData.EquipmentSlot.BodyArmour, null);
		equippedItems.Add(ItemData.EquipmentSlot.Shirt, null);
		equippedItems.Add(ItemData.EquipmentSlot.LegArmour, null);
		equippedItems.Add(ItemData.EquipmentSlot.Pants, null);
		equippedItems.Add(ItemData.EquipmentSlot.Shoes, null);
		equippedItems.Add(ItemData.EquipmentSlot.Backpack, null);
		equippedItems.Add(ItemData.EquipmentSlot.Fannypack, null);
		equippedItems.Add(ItemData.EquipmentSlot.Duffelbag, null);
	}

}