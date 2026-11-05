using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set; }

    [SerializeField] private Transform slotContainer;

    public Player player;
    private bool inventory_visible = false;
    private readonly List<GameObject> slots = new List<GameObject>();

    void Start()
    {
        player = FindAnyObjectByType<Player>();
        player.OnViewingInventory += HandleDisplayingOpenInventory;
        player.OnClosingInventory += HandleClosingInventory;
        gameObject.SetActive(false);
    }

    

    void HandleDisplayingOpenInventory()
    {
        if (!inventory_visible)
        {
            inventory_visible = true;
            gameObject.SetActive(true);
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

    void CreateSlot(Item item)
    {
        GameObject slot = new GameObject("Slot_" + item.item_name,
            typeof(RectTransform), typeof(Image), typeof(Button));
        slot.transform.SetParent(slotContainer, false);

        SpriteRenderer sr = item.GetComponent<SpriteRenderer>();

        Image img = slot.GetComponent<Image>();
        img.sprite = sr != null ? sr.sprite : null;
        img.preserveAspect = true;

        Button button = slot.GetComponent<Button>();
        button.onClick.AddListener(() => OnItemClicked(item));

        slots.Add(slot);
    }

    void OnItemClicked(Item item)
    {
        Debug.Log("Clicked " + item.item_name);
        // equip, use, show description, etc.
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
    }
}