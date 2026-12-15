using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set; }

    [SerializeField] private Transform slotContainer;

    public Player player;
    public bool inventory_visible { get; private set; }
    private readonly List<GameObject> slots = new List<GameObject>();

    public event Action OnDisplayingInventoryUI;
    public event Action OnHideInventoryUI;
    public event Action<Item> OnItemClicked;

    void Start()
    {
        player = FindAnyObjectByType<Player>();
        player.OnViewingInventory += HandleDisplayingOpenInventory;
        player.OnClosingInventory += HandleClosingInventory;
        inventory_visible = false;
        gameObject.SetActive(false);
    }

    void HandleDisplayingOpenInventory()
    {
        if (!inventory_visible)
        {
            inventory_visible = true;
            gameObject.SetActive(true);
            OnDisplayingInventoryUI?.Invoke();
        }

        ClearSlots(); // avoid duplicates if this fires more than once

        for (var i = 0; i < player.inventory.GetLength(0); i++)
        {
            for (var j = 0; j < player.inventory.GetLength(1); j++)
            {
                Item item = player.inventory[i, j];
                if (item != null)
                {
                    CreateSlot(item);
                }
            }
        }
    }

    void ItemClicked(Item _item)
    {
        Debug.Log("Clicked " + _item.item_name);
        OnItemClicked?.Invoke(_item);
        // equip, use, show description, etc.
    }

    void CreateSlot(Item item)
    {
        GameObject slot = new GameObject("Slot_" + item.item_name,
            typeof(RectTransform), typeof(Image), typeof(Button));
        slot.transform.SetParent(slotContainer, false);

        SpriteRenderer sr = slot.GetComponent<SpriteRenderer>();

        Image img = slot.GetComponent<Image>();
        Sprite sprite = Resources.Load<Sprite>(item.sprite_path);
        if (sprite != null)
        {
            img.sprite = sprite;
            img.preserveAspect = true;
        }
        else
        {
            Debug.LogWarning($"Sprite not found at path '{item.sprite_path}' for {item.item_name}");
        }

        Button button = slot.GetComponent<Button>();
        button.onClick.AddListener(() => ItemClicked(item));
        slots.Add(slot);
    }

    void ClearSlots()
    {
        foreach (GameObject slot in slots)
        {
            Destroy(slot);
        }
        slots.Clear();
    }

    void HandleClosingInventory()
    {
        inventory_visible = false;
        gameObject.SetActive(false);
        OnHideInventoryUI?.Invoke();
    }
}