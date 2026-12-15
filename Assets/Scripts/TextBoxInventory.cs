using UnityEngine;
using System;
using TMPro;

public class TextBoxInventory : MonoBehaviour
{
    public InventoryUI inventoryUI;
    public TMP_Text textMesh;
    private bool inventoryUI_visible;

    void Start()
    {
        textMesh = GetComponentInChildren<TMP_Text>();
        textMesh.text = "";
        inventoryUI = FindAnyObjectByType<InventoryUI>();
        inventoryUI.OnDisplayingInventoryUI += HandleInventoryUIActive;
        inventoryUI.OnHideInventoryUI += HandleInventoryUIHide;
        inventoryUI.OnItemClicked += HandleItemClicked;
        inventoryUI_visible = false;
        gameObject.SetActive(false);
    }

    void Update()
    {
        /*
        if (inventoryUI_visible)
        {

        }
        */
    }

    void HandleInventoryUIActive()
    {
        inventoryUI_visible = true;
        gameObject.SetActive(true);
    }

    void HandleInventoryUIHide()
    {
        inventoryUI_visible = false;
        textMesh.text = "";
        gameObject.SetActive(false);
    }

    void HandleItemClicked(Item _item)
    {
        LoadItemDescription(_item);
    }

    void LoadItemDescription(Item _item)
    {
        textMesh.text = _item.description;
        /*
        string[] lines = Item.Get(_item);
        foreach (string line in lines)
        {
            AddTextToPages(line);
        }
        */
    }
}
