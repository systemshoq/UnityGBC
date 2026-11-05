using System;
using System.Xml.Linq;
using UnityEngine;
using static ItemManager;

public class Item : MonoBehaviour
{
    public enum ItemType { CONSUMABLE, COLLECTIBLE, PERMANENT_WEAPON, GEM }

    public Player player;

    [field: SerializeField] public string item_name { get; private set; }
    [field: SerializeField] public string description { get; private set; }
    [field: SerializeField] public string sprite_path { get; private set; }
    [field: SerializeField] public bool equipped { get; private set; }
    [field: SerializeField] public bool acquired { get; private set; }
    [field: SerializeField] public float strength { get; private set; }
    [field: SerializeField] public float value { get; private set; }
    [field: SerializeField] public ItemType item_type { get; private set; }
    [field: SerializeField] public int mainWeaponRightHitbox { get; private set; }
    [field: SerializeField] public int mainWeaponUpHitbox { get; private set; }
    [field: SerializeField] public int mainWeaponDownHitbox { get; private set; }
    [field: SerializeField] public int mainWeaponLeftHitbox { get; private set; }
    [field: SerializeField] public int currentMenuLevel { get; set; }
    [field: SerializeField] public int currentMenuPosition { get; set; }

    public event Action OnPlayerCollision;



    private string[] item_names = { "book",  "book_2"};

    private void Start()
    {
        player = FindAnyObjectByType<Player>();
        player.OnItemCollision += HandlePlayerCollision;
    }

    void Update()
    {
        switch(name)
        {
            case "book":
                break;
            case "book_2":
                break;
            default:
                break;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;
        HandlePlayerCollision();
    }

    void HandlePlayerCollision()
    {

        Debug.Log("colliding with player/item____HANDLE");
        if (player.player_state == Player.PlayerState.FREE)
        {
            switch (item_type)
            {
                case ItemType.COLLECTIBLE:
                    gameObject.SetActive(false);
                    acquired = true;
                    player.HandleItemCollision(this);
                    break;
                default:
                    break;
            }
        }
    }
}
