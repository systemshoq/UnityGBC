using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class Item
{
    public enum ItemType { CONSUMABLE, COLLECTIBLE, PERMANENT_WEAPON, GEM }

    [field: SerializeField] public string item_name { get; private set; }
    [field: SerializeField] public string description { get; private set; }
    [field: SerializeField] public string sprite_path { get; private set; }
    [field: SerializeField] public bool equipped { get; private set; }
    [field: SerializeField] public bool acquired { get; private set; }
    [field: SerializeField] public float strength { get; private set; }
    [field: SerializeField] public float value { get; private set; }
    [field: SerializeField] public ItemType item_type { get; private set; }
    [field: SerializeField] public int[] itemHitboxes { get; private set; }
    [field: SerializeField] public int[] itemUseSprites { get; private set; }
    [field: SerializeField] public int itemRightHitbox { get; private set; }
    [field: SerializeField] public int itemUpHitbox { get; private set; }
    [field: SerializeField] public int itemDownHitbox { get; private set; }
    [field: SerializeField] public int itemLeftHitbox { get; private set; }
    [field: SerializeField] public int currentMenuLevel { get; set; }
    [field: SerializeField] public int currentMenuPosition { get; set; }

    public static Dictionary<string, Item> item_dictionary = new Dictionary<string, Item>();

    public Item(string _itemName, string _description, string _spritePath, bool _equipped,
                bool _acquired, float _strength, float _value, ItemType _itemType, int[] _itemHitboxes, int[] _itemUseSprites,
                int _itemRightHitbox, int _itemUpHitbox, int _itemDownHitbox, int _itemLeftHitbox)
    {
        item_name = _itemName;
        this.description = _description;
        sprite_path = _spritePath;
        this.equipped = _equipped;
        this.acquired = _acquired;
        this.strength = _strength;
        this.value = _value;
        item_type = _itemType;
        this.itemHitboxes = _itemHitboxes;
        this.itemUseSprites = _itemUseSprites;
        itemRightHitbox = _itemRightHitbox;
        itemUpHitbox = _itemUpHitbox;
        itemDownHitbox = _itemDownHitbox;
        itemLeftHitbox = _itemLeftHitbox;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Init()
    {
        var book = new Item(
            "book",
            "Dumbass, nerd ass, lame ass book",
            "Sprites/Items/book",
            false,
            false,
            0,
            0,
            ItemType.COLLECTIBLE,
            new int[4] { Animator.StringToHash("attack_right_fist"), 
                         Animator.StringToHash("attack_right_fist"), 
                         Animator.StringToHash("attack_right_fist"), 
                         Animator.StringToHash("attack_right_fist") },
            new int[4] { Animator.StringToHash("attack_right_fist"),
                         Animator.StringToHash("attack_right_fist"),
                         Animator.StringToHash("attack_right_fist"),
                         Animator.StringToHash("attack_right_fist") },
            1,
            1,
            1,
            1
            );
        item_dictionary.Add(book.item_name, book);

        var book_2 = new Item(
            "book_2",
            "This one is red, and cool as hell",
            "Sprites/Items/book_2",
            false,
            false,
            0,
            0,
            ItemType.COLLECTIBLE,
            new int[4] { Animator.StringToHash("attack_right_fist"),
                         Animator.StringToHash("attack_right_fist"),
                         Animator.StringToHash("attack_right_fist"),
                         Animator.StringToHash("attack_right_fist") },
            new int[4] { Animator.StringToHash("attack_right_fist"),
                         Animator.StringToHash("attack_right_fist"),
                         Animator.StringToHash("attack_right_fist"),
                         Animator.StringToHash("attack_right_fist") },
            1,
            1,
            1,
            1
            );
        item_dictionary.Add(book_2.item_name, book_2);
    }     


    public static Item Get(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            Debug.LogWarning("Inventory.Get called with a null or empty id");
            return null;
        }

        if (item_dictionary.TryGetValue(id, out Item item))
            return item;

        Debug.LogWarning("Missing item id: " + id);
        return null;
    }

}
