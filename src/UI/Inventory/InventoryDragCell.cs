using System;
using Godot;

public partial class InventoryDragCell : PanelContainer
{
    public string DragKey { get; set; } = "";
    public Action<string, Vector2> DropHandler { get; set; }

    public override Variant _GetDragData(Vector2 atPosition)
    {
        if (string.IsNullOrEmpty(DragKey))
            return default;

        Label preview = new Label { Text = DragKey };
        SetDragPreview(preview);
        return DragKey;
    }

    public override bool _CanDropData(Vector2 atPosition, Variant data)
    {
        return data.VariantType == Variant.Type.String && DropHandler != null;
    }

    public override void _DropData(Vector2 atPosition, Variant data)
    {
        DropHandler?.Invoke(data.AsString(), atPosition);
    }
}