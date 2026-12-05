using System;
using System.Collections.Generic;
using Godot;

public partial class StorageContainer
{

	public int Columns { get; } 
	public int Rows { get; } 

	private readonly List<ItemInstance> _items = new();
	public IReadOnlyList<ItemInstance> Items => _items;

	public bool CanPlaceItem(ItemInstance item, Vector2I position)
	{
		if (item == null || item.Data == null)
		{
			return false;
		}

		int itemWidth = item.Data.Width;
		int itemHeight = item.Data.Height;

		if (item.IsRotated)
		{
			itemWidth = item.Data.Height;
			itemHeight = item.Data.Width;
		}

		if (position.X < 0 || position.Y < 0 ||
			position.X + itemWidth > Columns ||
			position.Y + itemHeight > Rows)
		{
			return false;
		}

		foreach (ItemInstance existingItem in _items)
		{
			if (existingItem == item)
			{
				continue;
			}

			if (Overlaps(existingItem, position, itemWidth, itemHeight))
			{
				return false;
			}
		}

		return true;
	}

	private bool Overlaps(ItemInstance existingItem, Vector2I position, int width, int height)
	{
		Vector2I existingPosition = existingItem.GridPosition;

		int existingWidth = existingItem.Data.Width;
		int existingHeight = existingItem.Data.Height;

		if (existingItem.IsRotated)
		{
			existingWidth = existingItem.Data.Height;
			existingHeight = existingItem.Data.Width;
		}

		return position.X < existingPosition.X + existingWidth &&
			position.X + width > existingPosition.X &&
			position.Y < existingPosition.Y + existingHeight &&
			position.Y + height > existingPosition.Y;
	}

	public bool AddItem(ItemInstance item, Vector2I position)
	{
		if (!CanPlaceItem(item, position))
		{
			return false;
		}

		item.GridPosition = position;
		_items.Add(item);

		return true;
	}

	public bool RemoveItem(ItemInstance item)
	{
		return _items.Remove(item);
	}

	public bool TransferItemTo(ItemInstance item, StorageContainer destination, Vector2I position)
	{
		if (destination == null || destination == this)
		{
			return false;
		}

		if (item == null || item.Data == null)
		{
			return false;
		}

		if (!_items.Contains(item))
		{
			return false;
		}

		if (!destination.CanPlaceItem(item, position))
		{
			return false;
		}

		RemoveItem(item);

		destination.AddItem(item, position);

		return true;
		
	}

	public bool MoveItem(ItemInstance item, Vector2I newPosition)
	{
		if (item == null || item.Data == null)
		{
			return false;
		}

		if (!_items.Contains(item))
		{
			return false;
		}

		if (!CanPlaceItem(item, newPosition))
		{
			return false;
		}

		item.GridPosition = newPosition;
		return true;

	}

	public bool RotateItem(ItemInstance item)
	{
		if (item == null || item.Data == null)
		{
			return false;
		}

		if (!_items.Contains(item))
		{
			return false;
		}	

		bool previousRotation = item.IsRotated;
		item.IsRotated = !item.IsRotated;

		if (!CanPlaceItem(item, item.GridPosition))
		{
			item.IsRotated = previousRotation;
			return false;
		}

		return true;

	}

	public StorageContainer(int cols, int rows)
	{
		if (cols < 1 || rows < 1)
		{
			throw new ArgumentException("Storage dimensions must be at least 1x1.");
		}

		Columns = cols;
		Rows = rows;
	}

}
