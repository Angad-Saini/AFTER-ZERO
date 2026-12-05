using System;
using Godot;

public partial class ItemInstance 
{
	public ItemData Data { get; } 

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

	public bool IsRotated { get; set; } = false;

	public Vector2I GridPosition { get; set;}

	public ItemInstance(ItemData data, int quantity = 1)
	{
		Data = data ?? throw new ArgumentNullException(nameof(data));
		Quantity = quantity;
	}

}
