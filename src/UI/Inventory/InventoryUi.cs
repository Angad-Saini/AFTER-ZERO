using Godot;
using System.Collections.Generic;

public partial class InventoryUi : CanvasLayer
{
    private Player player;
    private Control root;
    private VBoxContainer nearbyContent;
    private VBoxContainer storageContent;
    private GridContainer equipmentSlots;
    private string pickupFeedback = "";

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

    public override void _Process(double delta)
    {
        if (IsOpen)
            RefreshNearby();
    }

    public void Toggle()
    {
        IsOpen = !IsOpen;
        root.Visible = IsOpen;
        Engine.TimeScale = IsOpen ? 0.15f : 1.0f;

        if (IsOpen)
            Refresh();
    }

    public override void _ExitTree()
    {
        Engine.TimeScale = 1.0f;
    }

    public void Refresh()
    {
        if (player == null)
            return;

        RefreshEquipment();
        RefreshNearby();
        RefreshStorage();
    }

    public void ShowPickupFeedback(string message)
    {
        pickupFeedback = message;

        if (IsOpen)
            RefreshNearby();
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
        {
            if (child.Name.ToString() == slotName + "Slot")
                return;
        }

        PanelContainer panel = new PanelContainer();
        panel.Name = slotName + "Slot";
        panel.CustomMinimumSize = new Vector2(0, 58);

        StyleBoxFlat style = new StyleBoxFlat();
        style.BgColor = new Color(0.094f, 0.094f, 0.094f);
        style.SetBorderWidthAll(1);
        style.BorderColor = new Color(0.188f, 0.188f, 0.188f);
        style.SetCornerRadiusAll(4);
        style.ContentMarginLeft = 8;
        style.ContentMarginTop = 8;
        style.ContentMarginRight = 8;
        style.ContentMarginBottom = 8;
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
        if (slotNode == null)
            return;

        Label itemLabel = slotNode.GetNodeOrNull<Label>("SlotContent/ItemName")
            ?? slotNode.GetNodeOrNull<Label>("VBoxContainer/ItemName")
            ?? slotNode.GetNodeOrNull<Label>("ItemName");

        if (itemLabel == null)
            return;

        ItemInstance item = player.Inventory.Equipment.EquippedItems[slot];
        itemLabel.Text = item == null ? "Empty" : item.Data.ItemName;
    }

    private void RefreshNearby()
    {
        ClearChildren(nearbyContent);
        nearbyContent.AddChild(new Label { Text = "NEARBY" });

        int nearbyCount = 0;

        foreach (Node node in GetTree().GetNodesInGroup("world_items"))
        {
            if (node is not WorldItem worldItem || worldItem.Item == null)
                continue;

            float distance = player.GlobalPosition.DistanceTo(worldItem.GlobalPosition);

            if (distance > 120.0f)
                continue;

            nearbyCount++;
            nearbyContent.AddChild(new Label
            {
                Text = worldItem.Item.Data.ItemName + "  ·  " + Mathf.RoundToInt(distance) + "m",
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            });
        }

        if (nearbyCount == 0)
        {
            nearbyContent.AddChild(new Label
            {
                Text = "No items nearby.",
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            });
        }
        else
        {
            nearbyContent.AddChild(new Label { Text = "Press E to pick up the closest item." });
        }

        if (!string.IsNullOrEmpty(pickupFeedback))
            nearbyContent.AddChild(new Label { Text = pickupFeedback });
    }

    private void RefreshStorage()
    {
        ClearChildren(storageContent);
        storageContent.AddChild(new Label { Text = "STORAGE" });

        IReadOnlyList<StorageContainer> containers = player.Inventory.AccessibleStorage;

        for (int i = 0; i < containers.Count; i++)
        {
            StorageContainer container = containers[i];
            string containerName = i == 0 ? "POCKETS" : "CONTAINER " + i;
            storageContent.AddChild(new Label { Text = containerName });

            GridContainer grid = new GridContainer
            {
                Columns = container.Columns,
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
            };

            string[,] cellText = new string[container.Rows, container.Columns];

            foreach (ItemInstance item in container.Items)
            {
                int width = item.IsRotated ? item.Data.Height : item.Data.Width;
                int height = item.IsRotated ? item.Data.Width : item.Data.Height;

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        int cellX = item.GridPosition.X + x;
                        int cellY = item.GridPosition.Y + y;

                        if (cellX < 0 || cellX >= container.Columns ||
                            cellY < 0 || cellY >= container.Rows)
                            continue;

                        cellText[cellY, cellX] = x == 0 && y == 0
                            ? item.Data.ItemName
                            : "·";
                    }
                }
            }

            for (int y = 0; y < container.Rows; y++)
            {
                for (int x = 0; x < container.Columns; x++)
                {
                    string text = string.IsNullOrEmpty(cellText[y, x]) ? "" : cellText[y, x];

                    PanelContainer cell = new PanelContainer
                    {
                        CustomMinimumSize = new Vector2(58, 48),
                        SizeFlagsHorizontal = Control.SizeFlags.ExpandFill
                    };

                    StyleBoxFlat cellStyle = new StyleBoxFlat();
                    cellStyle.BgColor = new Color(0.055f, 0.055f, 0.055f);
                    cellStyle.SetBorderWidthAll(1);
                    cellStyle.BorderColor = new Color(0.22f, 0.22f, 0.22f);
                    cell.AddThemeStyleboxOverride("panel", cellStyle);

                    Label cellLabel = new Label
                    {
                        Text = text,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        AutowrapMode = TextServer.AutowrapMode.Word,
                        ClipText = true
                    };

                    cell.AddChild(cellLabel);
                    grid.AddChild(cell);
                }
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
