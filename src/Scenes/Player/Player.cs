using Godot;

public partial class Player : CharacterBody2D
{
    public const float Speed = 500.0f;
    public const float Deceleration = 1500.0f;
    public const float Acceleration = 700.0f;
    private const float PickupRange = 120.0f;

    public InventoryComponent Inventory { get; private set; }
    private InventoryUi inventoryUi;

    public override void _Ready()
    {
        Inventory = new InventoryComponent(new EquipmentComponent());
        inventoryUi = GetNode<InventoryUi>("InventoryUI");
        inventoryUi.Initialize(this);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is not InputEventKey key || !key.Pressed || key.Echo)
            return;

        if (key.PhysicalKeycode == Key.Tab)
        {
            inventoryUi.Toggle();
            GetViewport().SetInputAsHandled();
        }
        else if (key.PhysicalKeycode == Key.E)
        {
            TryPickupNearbyItem();
            GetViewport().SetInputAsHandled();
        }
    }

    private void TryPickupNearbyItem()
    {
        WorldItem closestItem = null;
        float closestDistance = PickupRange;

        foreach (Node node in GetTree().GetNodesInGroup("world_items"))
        {
            if (node is not WorldItem worldItem || worldItem.Item == null)
                continue;

            float distance = GlobalPosition.DistanceTo(worldItem.GlobalPosition);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestItem = worldItem;
            }
        }

        if (closestItem == null)
        {
            inventoryUi.ShowPickupFeedback("No loot in reach.");
            return;
        }

        StorageContainer pockets = Inventory.BaseStorage;
        Vector2I position = FindFreePosition(pockets, closestItem.Item);

        if (position.X < 0)
        {
            inventoryUi.ShowPickupFeedback("Not enough space in your pockets.");
            return;
        }

        string itemName = closestItem.Item.Data.ItemName;

        if (Inventory.PickUpItem(closestItem, position))
        {
            inventoryUi.ShowPickupFeedback("Picked up " + itemName + ".");
            inventoryUi.Refresh();
        }
    }

    private Vector2I FindFreePosition(StorageContainer container, ItemInstance item)
    {
        for (int y = 0; y < container.Rows; y++)
        {
            for (int x = 0; x < container.Columns; x++)
            {
                Vector2I position = new Vector2I(x, y);

                if (container.CanPlaceItem(item, position))
                    return position;
            }
        }

        return new Vector2I(-1, -1);
    }

    public override void _PhysicsProcess(double delta)
    {
        if (inventoryUi != null && inventoryUi.IsOpen)
        {
            Velocity = Vector2.Zero;
            return;
        }

        Vector2 velocity = Velocity;
        Vector2 direction = Input.GetVector("LEFT", "RIGHT", "UP", "DOWN");

        if (direction != Vector2.Zero)
        {
            velocity.X = Mathf.MoveToward(velocity.X, direction.X * Speed, Acceleration * (float)delta);
            velocity.Y = Mathf.MoveToward(velocity.Y, direction.Y * Speed, Acceleration * (float)delta);
        }
        else
        {
            velocity.X = Mathf.MoveToward(velocity.X, 0.0f, Deceleration * (float)delta);
            velocity.Y = Mathf.MoveToward(velocity.Y, 0.0f, Deceleration * (float)delta);
        }

        Velocity = velocity;
        MoveAndSlide();
    }
}
