using Godot;

public partial class Player : CharacterBody2D
{
    public const float Speed = 500.0f;
    public const float Deceleration = 1500.0f;
    public const float Acceleration = 700.0f;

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
        if (@event is InputEventKey key &&
            key.Pressed &&
            !key.Echo &&
            key.PhysicalKeycode == Key.Tab)
        {
            inventoryUi.Toggle();
            GetViewport().SetInputAsHandled();
        }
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
