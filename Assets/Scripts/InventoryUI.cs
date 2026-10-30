using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set; }

    public Player player;
    private bool inventory_visible = false;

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
    }

    void HandleClosingInventory()
    {
        inventory_visible = false;
        gameObject.SetActive(false);
    }
}
