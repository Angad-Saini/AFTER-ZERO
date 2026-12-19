using Godot;
using System;
using System.Collections.Generic;

public partial class InventoryUi : CanvasLayer
{
    private sealed class DragRecord
    {
        public ItemInstance Item;
        public StorageContainer Source;
        public WorldItem WorldItem;
    }

    private Player player;
    private Control root;
    private VBoxContainer nearbyContent;
    private VBoxContainer storageContent;
    private GridContainer equipmentSlots;
    private readonly Dictionary<string, DragRecord> dragItems = new();
    private int dragCounter;

    public bool IsOpen { get; private set; }

    public void Initialize(Player owner)
    {
        player = owner;
        root = GetNode<Control>("Root");
        nearbyContent = GetNode<VBoxContainer>("Root/Panels/NearbyPanel/MarginContainer/NearbyContent");
        storageContent = GetNode<VBoxContainer>("Root/Panels/StoragePanel/MarginContainer/StorageContent");
        equipmentSlots = GetNode<GridContainer>("Root/Panels/EquipmentPanel/MarginContainer/EquipmentContent/EquipmentSlots");
        root.Visible = false;
        AddMissingEquipmentSlots();
        Refresh();
    }

    public void Toggle()
    {
        IsOpen = !IsOpen;
        root.Visible = IsOpen;
        Engine.TimeScale = IsOpen ? 0.15f : 1.0f;
        if (IsOpen) Refresh();
    }

    public override void _ExitTree() => Engine.TimeScale = 1.0f;

    public void Refresh()
    {
        if (player == null) return;
        RefreshEquipment();
        RefreshNearby();
        RefreshStorage();
    }

    private void AddMissingEquipmentSlots()
    {
        AddEquipmentSlotIfMissing("BACKPACK");
        AddEquipmentSlotIfMissing("FANNYPACK");
        AddEquipmentSlotIfMissing("DUFFELBAG");
    }

    private void AddEquipmentSlotIfMissing(string slotName)
    {
        foreach (Node child in equipmentSlots.GetChildren())
            if (child.Name.ToString() == slotName + "Slot") return;

        PanelContainer panel = new PanelContainer { Name = slotName + "Slot", CustomMinimumSize = new Vector2(0, 58) };
        StyleBoxFlat style = new StyleBoxFlat();
        style.BgColor = new Color(0.094f, 0.094f, 0.094f);
        style.SetBorderWidthAll(1);
        style.BorderColor = new Color(0.188f, 0.188f, 0.188f);
        style.SetCornerRadiusAll(4);
        style.ContentMarginLeft = style.ContentMarginTop = style.ContentMarginRight = style.ContentMarginBottom = 8;
        panel.AddThemeStyleboxOverride("panel", style);
        VBoxContainer content = new VBoxContainer();
        content.AddChild(new Label { Text = slotName });
        content.AddChild(new Label { Name = "ItemName", Text = "Empty" });
        panel.AddChild(content);
        equipmentSlots.AddChild(panel);
    }

    private void RefreshEquipment()
    {
        UpdateEquipmentSlot("HeadwearSlot", ItemData.EquipmentSlot.Headwear);
        UpdateEquipmentSlot("BodyArmourSlot", ItemData.EquipmentSlot.BodyArmour);
        UpdateEquipmentSlot("ShirtSlot", ItemData.EquipmentSlot.Shirt);
        UpdateEquipmentSlot("LegArmourSlot", ItemData.EquipmentSlot.LegArmour);
        UpdateEquipmentSlot("PantsSlot", ItemData.EquipmentSlot.Pants);
        UpdateEquipmentSlot("ShoesSlot", ItemData.EquipmentSlot.Shoes);
        UpdateEquipmentSlot("BACKPACKSlot", ItemData.EquipmentSlot.Backpack);
        UpdateEquipmentSlot("FANNYPACKSlot", ItemData.EquipmentSlot.Fannypack);
        UpdateEquipmentSlot("DUFFELBAGSlot", ItemData.EquipmentSlot.Duffelbag);
    }

    private void UpdateEquipmentSlot(string nodeName, ItemData.EquipmentSlot slot)
    {
        Node slotNode = equipmentSlots.GetNodeOrNull(nodeName);
        if (slotNode == null) return;
        Label itemLabel = slotNode.GetNodeOrNull<Label>("SlotContent/ItemName")
            ?? slotNode.GetNodeOrNull<Label>("VBoxContainer/ItemName")
            ?? slotNode.GetNodeOrNull<Label>("ItemName");
        if (itemLabel == null) return;
        ItemInstance item = player.Inventory.Equipment.EquippedItems[slot];
        itemLabel.Text = item == null ? "Empty" : item.Data.ItemName;
    }

    private void RefreshNearby()
    {
        ClearChildren(nearbyContent);
        nearbyContent.AddChild(new Label { Text = "NEARBY" });
        int count = 0;

        foreach (Node node in GetTree().GetNodesInGroup("world_items"))
        {
            if (node is not WorldItem worldItem || worldItem.Item == null) continue;
            float distance = player.GlobalPosition.DistanceTo(worldItem.GlobalPosition);
            if (distance > 120.0f) continue;
            count++;

            InventoryDragCell nearbyItem = new InventoryDragCell
            {
                DragKey = RegisterWorldDrag(worldItem),
                CustomMinimumSize = new Vector2(0, 42),
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };
            nearbyItem.AddChild(new Label
            {
                Text = worldItem.Item.Data.ItemName + "  ·  " + Mathf.RoundToInt(distance) + " px",
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                MouseFilter = Control.MouseFilterEnum.Ignore
            });
            nearbyItem.GuiInput += input =>
            {
                if (input is InputEventMouseButton mouse && mouse.Pressed &&
                    mouse.ButtonIndex == MouseButton.Left && mouse.CtrlPressed)
                {
                    PickUpWorldItem(worldItem);
                    nearbyItem.AcceptEvent();
                }
            };
            nearbyContent.AddChild(nearbyItem);
        }

        if (count == 0)
            nearbyContent.AddChild(new Label { Text = "No items nearby." });
        else
            nearbyContent.AddChild(new Label { Text = "Ctrl + click or drag loot into storage." });

        InventoryDragCell dropZone = new InventoryDragCell
        {
            CustomMinimumSize = new Vector2(0, 64),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            DropHandler = (key, at) => HandleWorldDrop(key)
        };
        StyleBoxFlat dropStyle = new StyleBoxFlat();
        dropStyle.BgColor = new Color(0.18f, 0.07f, 0.07f);
        dropStyle.SetBorderWidthAll(1);
        dropStyle.BorderColor = new Color(0.55f, 0.20f, 0.20f);
        dropZone.AddThemeStyleboxOverride("panel", dropStyle);
        dropZone.AddChild(new Label
        {
            Text = "DROP HERE  ·  WORLD",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        });
        nearbyContent.AddChild(dropZone);
    }

    private void PickUpWorldItem(WorldItem worldItem)
    {
        Vector2I position = FindFreePosition(player.Inventory.BaseStorage, worldItem.Item);
        if (position.X < 0) return;
        if (player.Inventory.PickUpItem(worldItem, position)) Refresh();
    }

    private Vector2I FindFreePosition(StorageContainer container, ItemInstance item)
    {
        for (int y = 0; y < container.Rows; y++)
            for (int x = 0; x < container.Columns; x++)
                if (container.CanPlaceItem(item, new Vector2I(x, y)))
                    return new Vector2I(x, y);
        return new Vector2I(-1, -1);
    }

    private string RegisterDrag(ItemInstance item, StorageContainer source, WorldItem worldItem = null)
    {
        string key = "item_" + (++dragCounter);
        dragItems[key] = new DragRecord { Item = item, Source = source, WorldItem = worldItem };
        return key;
    }

    private string RegisterWorldDrag(WorldItem worldItem)
    {
        string key = "world_" + (++dragCounter);
        dragItems[key] = new DragRecord { Item = worldItem.Item, WorldItem = worldItem };
        return key;
    }

    private void HandleGridDrop(string key, StorageContainer destination, Vector2I position)
    {
        if (!dragItems.TryGetValue(key, out DragRecord record)) return;
        bool success = false;
        if (record.WorldItem != null)
        {
            success = destination.AddItem(record.Item, position);
            if (success)
            {
                record.WorldItem.GetParent().RemoveChild(record.WorldItem);
                record.WorldItem.QueueFree();
            }
        }
        else if (record.Source != null && record.Source != destination)
            success = record.Source.TransferItemTo(record.Item, destination, position);
        else if (record.Source == destination)
            success = destination.MoveItem(record.Item, position);

        dragItems.Clear();
        if (success) { player.Inventory.RefreshAccessibleStorage(); Refresh(); }
    }

    private void HandleWorldDrop(string key)
    {
        if (!dragItems.TryGetValue(key, out DragRecord record)) return;
        if (record.WorldItem == null)
        {
            Node world = GetTree().CurrentScene?.GetNodeOrNull("World") ?? GetTree().CurrentScene;
            if (world != null && record.Source != null)
                player.Inventory.DropItem(record.Item, record.Source, world, player.GlobalPosition + new Vector2(48, 0));
        }
        dragItems.Clear();
        Refresh();
    }

    private void RefreshStorage()
    {
        ClearChildren(storageContent);
        storageContent.AddChild(new Label { Text = "STORAGE" });
        IReadOnlyList<StorageContainer> containers = player.Inventory.AccessibleStorage;

        for (int i = 0; i < containers.Count; i++)
        {
            StorageContainer container = containers[i];
            storageContent.AddChild(new Label { Text = i == 0 ? "POCKETS" : "CONTAINER " + i });
            GridContainer grid = new GridContainer
            {
                Columns = container.Columns,
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };

            ItemInstance[,] occupied = new ItemInstance[container.Rows, container.Columns];
            foreach (ItemInstance item in container.Items)
            {
                int w = item.IsRotated ? item.Data.Height : item.Data.Width;
                int h = item.IsRotated ? item.Data.Width : item.Data.Height;
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        if (item.GridPosition.Y + y < container.Rows && item.GridPosition.X + x < container.Columns)
                            occupied[item.GridPosition.Y + y, item.GridPosition.X + x] = item;
            }

            for (int y = 0; y < container.Rows; y++)
            for (int x = 0; x < container.Columns; x++)
            {
                ItemInstance item = occupied[y, x];
                bool anchor = item != null && item.GridPosition == new Vector2I(x, y);
                InventoryDragCell cell = new InventoryDragCell
                {
                    CustomMinimumSize = new Vector2(58, 48),
                    SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
                    DragKey = anchor ? RegisterDrag(item, container) : ""
                };
                StyleBoxFlat style = new StyleBoxFlat();
                style.BgColor = item == null ? new Color(0.055f, 0.055f, 0.055f) : new Color(0.12f, 0.16f, 0.17f);
                style.SetBorderWidthAll(1);
                style.BorderColor = new Color(0.22f, 0.22f, 0.22f);
                cell.AddThemeStyleboxOverride("panel", style);
                cell.DropHandler = (key, at) => HandleGridDrop(key, container, new Vector2I(x, y));
                cell.AddChild(new Label
                {
                    Text = anchor ? item.Data.ItemName : item == null ? "" : "·",
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    AutowrapMode = TextServer.AutowrapMode.Word,
                    ClipText = true,
                    MouseFilter = Control.MouseFilterEnum.Ignore
                });
                grid.AddChild(cell);
            }
            storageContent.AddChild(grid);
        }
    }

    private void ClearChildren(Node parent)
    {
        foreach (Node child in parent.GetChildren())
        {
            parent.RemoveChild(child);
            child.QueueFree();
        }
    }
}