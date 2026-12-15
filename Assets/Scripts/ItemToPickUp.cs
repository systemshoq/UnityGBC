using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemToPickUp : MonoBehaviour
{
    [field: SerializeField] public string item_name { get; private set; }
    public Player player;
    public Item item;
    public SpriteRenderer sr;
    public event Action OnPlayerCollision;

    void Awake()
    {
        player = FindAnyObjectByType<Player>();
        player.OnItemCollision += HandlePlayerCollision;
        sr = GetComponent<SpriteRenderer>();
        item = Item.Get(item_name);
        Debug.Log(item.item_name);
        
        Sprite sprite = Resources.Load<Sprite>(item.sprite_path);
        Debug.Log($"sprite path: {item.sprite_path}");

        if (sprite != null)
        {
            sr.sprite = sprite;
        }
        else
        {
            Debug.LogWarning("Sprite not found at path: " + item.sprite_path);
        }
        
    }

    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        HandlePlayerCollision();
    }

    void HandlePlayerCollision()
    {
        
        if (player.player_state == Player.PlayerState.FREE)
        {
            switch (item.item_type)
            {
                case Item.ItemType.COLLECTIBLE:
                    gameObject.SetActive(false);
                    //item.acquired = true;
                    player.HandleItemCollision(this);
                    break;
                default:
                    break;
            }
        }
        
    }
}