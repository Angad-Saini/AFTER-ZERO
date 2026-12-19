using Godot;

public partial class WorldItem : Area2D
{
    [Export] public ItemData ItemData { get; set; }

    public ItemInstance Item { get; private set; }

    public override void _Ready()
    {
        AddToGroup("world_items");

        if (Item == null && ItemData != null)
            Item = new ItemInstance(ItemData);

        UpdateLabel();
    }

    public void Initialize(ItemInstance item)
    {
        Item = item;
        UpdateLabel();
    }

    private void UpdateLabel()
    {
        Label label = GetNodeOrNull<Label>("Label");

        if (label != null && Item != null)
            label.Text = Item.Data.ItemName;
    }
}
