using System;
using UnityEngine;
using UnityEngine.UI;

public class InGameUI : MonoBehaviour
{

    public static InGameUI Instance { get; private set; }
    [SerializeField] private Image ui_image;
    [SerializeField] private Button ui_image_button;

    public Player player;

    public bool clicked { get; private set; }

    private void Awake()
    {
        ui_image_button.onClick.AddListener(HandleUIClick);

        player = FindAnyObjectByType<Player>();
        player.OnViewingInventory += HandleViewingInventory;
        player.OnClosingInventory += HandleClosingInventory;

        
    }


    void HandleUIClick()
    {
        if (clicked == false)
        {
            clicked = true;
        }
        
    }

    void HandleViewingInventory()
    {
        clicked = false;
    }

    void HandleClosingInventory()
    {
        clicked = false;
    }

}
