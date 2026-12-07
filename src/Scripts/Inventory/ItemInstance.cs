using System;
using Godot;

public partial class ItemInstance 
{
	public ItemData Data { get; } 

	public StorageContainer Container { get; private set;}

	private int _quantity = 1;
	public int Quantity
	{
		get => _quantity;
		set => _quantity = Mathf.Clamp(value, 1, Data.MaxStack);
	}

	private float _condition = 100.0f;
	public float Condition
	{
		get => _condition;
		set => _condition = Mathf.Clamp(value, 0.0f, 100.0f);
	}

	private bool _isRotated = false;
	public bool IsRotated
	{
		get => _isRotated; 
		set => _isRotated = value;
	}

	public Vector2I GridPosition { get; set;}

	public void MakeStorage(ItemData data)
	{
		if (data.IsStorage)
		{
			Container = new StorageContainer(data.StorageColumns, data.StorageRows);
		}
	}

	public ItemInstance(ItemData data, int quantity = 1)
	{
		Data = data ?? throw new ArgumentNullException(nameof(data));
		Quantity = quantity;
		MakeStorage(data);
	}

}
