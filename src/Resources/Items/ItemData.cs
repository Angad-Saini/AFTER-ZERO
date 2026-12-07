using Godot;
using System;
using System.ComponentModel;

[GlobalClass]
public partial class ItemData : Resource
{

	public enum Rarity
	{
		Common,
		Uncommon,
		Rare,
		Epic,
		Legendary,
		Mythic,
		Divine,
	}

	public enum Category
	{
		Medical,
		Food,
		Equipment,
		Weapon,
	}

	public enum EquipmentSlot
	{
		None,
		Headwear,
		BodyArmour,
		Shirt,
		LegArmour,
		Pants,
		Shoes,
		Backpack,
		Fannypack,
		Duffelbag
	}

	// ITEM NAME
	[Export] public string ItemName = "";	

	// ITEM DESCRIPTION
	[Export] public string ItemDescription = "";

	// ITEM SPRITE (ICON)
	[Export] public Texture2D Icon;

	// GRID SIZE 1x1 (width x height)
	[Export] public int Width = 1;
	[Export] public int Height = 1;

	// ITEM RARITY
	[Export] public Rarity ItemRarity = Rarity.Uncommon;

	// CATEGORY
	[Export] public Category ItemCategory = Category.Equipment;

	[Export] public EquipmentSlot EquipSlot = EquipmentSlot.None;

	[Export] public int MaxStack = 1;

	[Export] public bool IsStorage = false;
	[Export] public int StorageColumns = 0;
	[Export] public int StorageRows = 0;

}
