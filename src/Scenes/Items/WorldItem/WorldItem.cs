using Godot;
using System;

public partial class WorldItem : Area2D
{
	public ItemInstance Item { get; private set; }

	public void Initialize(ItemInstance item)
	{
		Item = item;	
	}
}	