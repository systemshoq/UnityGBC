using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using static Macros;

public class Player : MonoBehaviour
{
    public StartGameUI startGameUI;
    public InGameUI inGameUI;
    public PlayerControlsUI playerControlsUI;
    public Animator animator;
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public Camera camera;
    public Keyboard keyboard;
    public SpeakBlock speak_block;

    public enum PlayerState { FREE, CAMERA_TRANSITIONING, ACTION_KEY_PRESSED, INVENTORY, INACTIVE, INTERACTING_WITH_SPEAKBLOCK}
    private int init_direction_held;
    [SerializeField] private float movement_speed = 0;
    [SerializeField] private float x_speed = 0;
    [SerializeField] private float y_speed = 0;
    [SerializeField] private CameraManager camera_manager;
    [SerializeField] private SpeakBlock current_speakBlock;

    [Header("Joystick / gamepad (behaves like WASD: 8 directions, full speed)")]
    [SerializeField] private FloatingJoystick joystick;
    [Tooltip("How far the stick must be pushed (0-1) before it registers.")]
    [SerializeField, Range(0.1f, 0.9f)] private float stickThreshold = 0.3f;
    [Tooltip("Speed multiplier when moving diagonally (your previous value was 0.65).")]
    [SerializeField] private float diagonal_speed_multiplier = 0.65f;

    public event Action<int, float> OnScreenTransitioning;
    public event Action OnItemCollision;
    public event Action OnViewingInventory;
    public event Action OnClosingInventory;
    public event Action<SpeakBlock> OnInteractingWithSpeakBlock;

    public bool inventory_key { get; private set; }

    public bool right_key { get; private set; }
    public bool up_key { get; private set; }
    public bool left_key { get; private set; }
    public bool down_key { get; private set; }

    public bool right_action { get; private set; }
    public bool left_action { get; private set; }

    private int right_equipment { get; set; }
    private int left_equipment { get; set; }

    public float worldMinX = 0f, worldMaxX = 40f;
    public float worldMinY = 0f, worldMaxY = 22.5f;

    public PlayerState player_state { get; private set; }

    private int transition_direction;
    private float screenTransitionTargetX, screenTransitionTargetY;

    private float action_key_cooldown_duration = 0.5f;
    private float action_key_cooldown_timer = 0f;
    private bool speakBlock_in_range = false;
    private bool is_facing_interactive_object = false;
    private bool can_accept_input = true;
    private bool action_key_pressed = false;
    private int current_direction = DOWN;
    private int action_direction = DOWN;
    private int[] sprites = new int[4];
    private int[] right_action_sprites = new int[4];
    private int[] left_action_sprites = new int[4];

    static readonly int walk_right_hash = Animator.StringToHash("walking_right");
    static readonly int walk_up_hash = Animator.StringToHash("walking_up");
    static readonly int walk_left_hash = Animator.StringToHash("walking_left");
    static readonly int walk_down_hash = Animator.StringToHash("walking_down");

    static readonly int attack_right_fist_hash = Animator.StringToHash("attack_right_fist");
    static readonly int attack_up_fist_hash = Animator.StringToHash("attack_up_fist");
    static readonly int attack_left_fist_hash = Animator.StringToHash("attack_left_fist");
    static readonly int attack_down_fist_hash = Animator.StringToHash("attack_down_fist");

    public float uiHeight = 16f; // UI_HEIGHT in world units

    public Item[,] inventory { get; private set; }
    public int inventory_count {get; private set;}



    void Start()
    {
        camera = Camera.main;
        camera_manager.OnFinishTransition += FinishTransition;

        keyboard = Keyboard.current;

        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        startGameUI = FindAnyObjectByType<StartGameUI>();
        startGameUI.OnGameStart += EnablePhysics;

        inGameUI = FindAnyObjectByType<InGameUI>();

        playerControlsUI = FindAnyObjectByType<PlayerControlsUI>();

        player_state = PlayerState.INACTIVE;
        animator.speed = 0;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        sprites[RIGHT] = walk_right_hash;
        sprites[UP] = walk_up_hash;
        sprites[LEFT] = walk_left_hash;
        sprites[DOWN] = walk_down_hash;

        right_action_sprites[RIGHT] = attack_right_fist_hash;
        right_action_sprites[UP] = attack_up_fist_hash;
        right_action_sprites[LEFT] = attack_left_fist_hash;
        right_action_sprites[DOWN] = attack_down_fist_hash;

        left_action_sprites[RIGHT] = attack_right_fist_hash;
        left_action_sprites[UP] = attack_up_fist_hash;
        left_action_sprites[LEFT] = attack_left_fist_hash;
        left_action_sprites[DOWN] = attack_down_fist_hash;


        right_equipment = 0;
        left_equipment = 0;

        inventory = new Item[3, 5];
        inventory_count = 0;
    }

    void EnablePhysics()
    {
        startGameUI.OnGameStart -= EnablePhysics;
        Debug.Log("Physics now in motion!");
    }

   
    public void SetPlayerState(PlayerState state)
    {
        player_state = state;
    }

    void FixedUpdate()
    {
        switch (player_state)
        {
            case PlayerState.FREE:
                UpdateWhileFree();
                break;
            case PlayerState.CAMERA_TRANSITIONING:
                UpdateWhileCameraTransitioning();
                break;
            case PlayerState.ACTION_KEY_PRESSED:
                UpdateWhileAction();
                break;
            case PlayerState.INVENTORY:
                UpdateWhileInventory();
                break;
            case PlayerState.INTERACTING_WITH_SPEAKBLOCK:
                
                break;
            default:
                break;

                
        }
        // Single place where velocity is applied
        rb.linearVelocity = new Vector2(x_speed, y_speed);

        // Count down the timer
        if (action_key_cooldown_timer > 0f)
        {
            action_key_cooldown_timer -= Time.deltaTime;
        }
    }

    void UpdateWhileFree()  
    {
        SetPlayerMovementSpeedInEachDirection();
        SetPlayerDirectionSprite();
        CheckScreenTransitionTrigger();
        CheckForInput(keyboard);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("SpeakBlock")) return;
        if (collision.gameObject.TryGetComponent(out SpeakBlock block))
        {
            current_speakBlock = block;
        }
        speakBlock_in_range = true;
        current_speakBlock.OnTextBoxCreation += HandleTextBoxCreation;
        current_speakBlock.OnTextBoxDestruction += HandleTextBoxDestruction;
        Vector2 dir = gameObject.transform.position - collision.transform.position;
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            if (dir.x > 0 && current_direction == LEFT) // player is on the right side 
            {
                is_facing_interactive_object = true;
            }
            else if (dir.x < 0 && current_direction == RIGHT) // player is on the left side
            {
                is_facing_interactive_object = true;
            }
        }
        else
        {
            if (dir.y > 0 && current_direction == DOWN) // player is on the top
            {
                is_facing_interactive_object = true;
            }
            else if (dir.y < 0 && current_direction == UP) // player is on the bottom
            {
                is_facing_interactive_object = true;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("SpeakBlock")) return;
        // Only react if this is the block we're currently tracking
        if (current_speakBlock != null &&
            collision.gameObject == current_speakBlock.gameObject)
        {
            current_speakBlock.OnTextBoxCreation -= HandleTextBoxCreation;
            current_speakBlock.OnTextBoxDestruction -= HandleTextBoxDestruction;
            current_speakBlock = null;
            speakBlock_in_range = false;
            is_facing_interactive_object = false;
        }
    }

    public void HandleItemCollision(Item item)
    {
        switch (item.item_type)
        {
            case Item.ItemType.COLLECTIBLE:
                //inventory[inventory_count] = item;
                inventory_count++;

                bool _itemPlacedInInventory = false;
                for (int i = 0; i < inventory.GetLength(0); i++)
                {
                    for (int j = 0; j < inventory.GetLength(1); j++)
                    {
                        if (inventory[i, j] == null && _itemPlacedInInventory == false)
                        {
                            inventory[i, j] = item;
                            inventory[i, j].currentMenuLevel = i;
                            inventory[i, j].currentMenuPosition = j;
                            _itemPlacedInInventory = true;
                        }
                    }
                }
                break;
            default:
                break;
        }
    }

    void HandleTextBoxCreation()
    {

    }

    void HandleTextBoxDestruction()
    {
        Debug.Log("Textbox destroyed!");
        player_state = PlayerState.FREE;
        can_accept_input = true;
        animator.speed = 1f;
    }

    void UpdateWhileCameraTransitioning()
    {
        switch (transition_direction)
        {
            case RIGHT:
                x_speed = 1;
                break;
            case UP:
                y_speed = 1;
                break;
            case LEFT:
                x_speed = -1;
                break;
            case DOWN:
                y_speed = -1;
                break;
            default:
                break;
        }
    }

    void UpdateWhileInventory()
    {
        if (action_key_cooldown_timer <= 0f)
        {
            inventory_key = IsDown(keyboard?.tabKey);
            if (inventory_key || inGameUI.clicked   )
            {
                inventory_key = false;
                action_key_cooldown_timer = action_key_cooldown_duration;
                player_state = PlayerState.FREE;
                playerControlsUI.gameObject.SetActive(true);
                OnClosingInventory?.Invoke();
            }
        }


    }

    void UpdateWhileAction()
    {

    }

    // Null-safe key check (Keyboard.current or the key itself may be null on mobile)
    static bool IsDown(KeyControl key) => key != null && key.isPressed;
    static bool WasPressed(KeyControl key) => key != null && key.wasPressedThisFrame;

    Vector2Int ReadStickDirection()
    {
        Vector2 raw = Vector2.zero;

        // 1) On-screen floating joystick
        if (joystick != null)
            raw = joystick.Direction;

        // 2) Gamepad left stick
        if (raw == Vector2.zero && Gamepad.current != null)
            raw = Gamepad.current.leftStick.ReadValue();

        return SnapToEightDirections(raw);
    }

    Vector2Int SnapToEightDirections(Vector2 raw)
    {
        if (raw.magnitude < stickThreshold)
            return Vector2Int.zero;

        // Round the angle to the nearest 45 degrees, then turn it into -1/0/1 per axis
        float step = Mathf.PI / 4f;
        float snapped = Mathf.Round(Mathf.Atan2(raw.y, raw.x) / step) * step;

        return new Vector2Int(
            Mathf.RoundToInt(Mathf.Cos(snapped)),
            Mathf.RoundToInt(Mathf.Sin(snapped)));
    }

    void CheckForInput(Keyboard keyboard)
    {
        if (can_accept_input == true)
        {
            Vector2Int stick = ReadStickDirection();

            // Keyboard, on-screen arrow buttons and joystick/gamepad all feed the same flags
            right_key = IsDown(keyboard?.dKey) || playerControlsUI.rightArrowButtonClicked || stick.x > 0;
            up_key = IsDown(keyboard?.wKey) || playerControlsUI.upArrowButtonClicked || stick.y > 0;
            left_key = IsDown(keyboard?.aKey) || playerControlsUI.leftArrowButtonClicked || stick.x < 0;
            down_key = IsDown(keyboard?.sKey) || playerControlsUI.downArrowButtonClicked || stick.y < 0;
            inventory_key = IsDown(keyboard?.tabKey) || inGameUI.clicked;
        }
        if (action_key_cooldown_timer <= 0f)
        {

            right_action = IsDown(keyboard?.lKey) || playerControlsUI.rightActionButtonClicked;
            left_action = IsDown(keyboard?.kKey) || playerControlsUI.leftActionButtonClicked;

            if (right_action || left_action)
            {
                if(speakBlock_in_range && is_facing_interactive_object)
                {
                    action_key_cooldown_timer = action_key_cooldown_duration;
                    action_key_pressed = true;
                    can_accept_input = false;
                    x_speed = 0;
                    y_speed = 0;
                    animator.speed = 0f;
                    player_state = PlayerState.INTERACTING_WITH_SPEAKBLOCK;
                    OnInteractingWithSpeakBlock?.Invoke(current_speakBlock);
                } else
                {
                    action_key_cooldown_timer = action_key_cooldown_duration;
                    action_direction = current_direction;
                    action_key_pressed = true;
                    can_accept_input = false;
                    animator.speed = 1f;
                    x_speed = 0;
                    y_speed = 0;
                    player_state = PlayerState.ACTION_KEY_PRESSED;

                    if (right_action)
                    {
                        Debug.Log($"{right_action_sprites[action_direction]}");
                        if (right_equipment == 0)
                        {

                        }
                        animator.Play(right_action_sprites[current_direction]);
                        right_action = false;
                    }
                    else if (left_action)
                    {
                        Debug.Log($"{current_direction}");
                        if (left_equipment == 0)
                        {

                        }
                        animator.Play(left_action_sprites[action_direction]);
                        left_action = false;
                    }
                }

                

            }

            if (inventory_key)
            {
                player_state = PlayerState.INVENTORY;
                playerControlsUI.gameObject.SetActive(false);
                OnViewingInventory?.Invoke();
                inventory_key = false;
                x_speed = 0;
                y_speed = 0;
                animator.speed = 0f;
                action_key_cooldown_timer = action_key_cooldown_duration;
            }
        }
        
        
    }

    void SetPlayerDirectionSprite()
    {
        
        if (y_speed == 0)
        {
            if (x_speed > 0) { current_direction = RIGHT; }
            if (x_speed < 0) { current_direction = LEFT; }
            /*
            if (isCollidingVert and (current_direction == LEFT or current_direction == RIGHT))
            {
                if (up_key) { face = UP; }
                else if (down_key) { face = DOWN; }
            }*/
        }else if (x_speed == 0)
        {
            if (y_speed > 0) { current_direction = UP; }
            if (y_speed < 0) { current_direction = DOWN; }
            /*
            if (isCollidingHoriz and (face == DOWN or face == UP))
            {
                if (left_key) { face = LEFT; }
                else if (right_key) { face = RIGHT; }
            }*/
        } else
        {
            if (x_speed > 0) { current_direction = RIGHT; }
            if (x_speed < 0) { current_direction = LEFT; }
        }
        if (x_speed == 0 && y_speed == 0)
        {
            animator.speed = 0;
        }
        else
        {
            animator.speed = 1f;
        }
        animator.Play(sprites[current_direction]);
    }

    void SetPlayerActionSprite(int actionDirection)
    {

    }

    void SetPlayerMovementSpeedInEachDirection()
    {
        float x = (right_key ? 1 : 0) - (left_key ? 1 : 0);
        float y = (up_key ? 1 : 0) - (down_key ? 1 : 0);

        // Diagonal movement is scaled down so it isn't faster than straight movement
        bool diagonal = x != 0 && y != 0;
        float speed = diagonal ? movement_speed * diagonal_speed_multiplier : movement_speed;

        x_speed = x * speed;
        y_speed = y * speed;
    }

    void CheckScreenTransitionTrigger()
    {
        const float eps = 0.01f;

        float viewH = camera.orthographicSize * 2f;
        float viewW = viewH * camera.aspect;
        float viewLeft = camera.transform.position.x - viewW / 2f;
        float viewRight = camera.transform.position.x + viewW / 2f;
        float viewTop = camera.transform.position.y + viewH / 2f;
        float viewBottom = camera.transform.position.y - viewH / 2f;

        float x = transform.position.x;
        float y = transform.position.y;
        float spriteW = sr.bounds.size.x;
        float spriteH = sr.bounds.size.y;

        if (right_key
            && x + spriteW / 3f > viewRight
            && Mathf.Abs(viewRight - worldMaxX) > eps)
        {
            screenTransitionTargetX = viewRight + viewW - (camera.orthographicSize * camera.aspect);
            BeginTransition(RIGHT, screenTransitionTargetX);
        }
        else if (left_key
                 && x - spriteW / 3f < viewLeft
                 && Mathf.Abs(viewLeft - worldMinX) > eps)
        {
            screenTransitionTargetX = viewLeft - viewW + (camera.orthographicSize * camera.aspect);
            BeginTransition(LEFT, screenTransitionTargetX);
        }
        else if (down_key
                 && y - (spriteH / 2) <= viewBottom
                 && Mathf.Abs(viewBottom - worldMinY) > eps)
        {
            screenTransitionTargetY = viewBottom - camera.orthographicSize + (viewH / 9);
            BeginTransition(DOWN, screenTransitionTargetY);
        }
        else if (up_key
                 && y + spriteH / 2f > viewTop - (viewH / 9)
                 && Mathf.Abs(viewTop - worldMaxY) > eps)
        {
            screenTransitionTargetY = viewTop + camera.orthographicSize - (viewH / 9);
            BeginTransition(UP, screenTransitionTargetY);
        }
    }

    void BeginTransition(int transitionDirection, float targetScreenPosition)
    {
        transition_direction = transitionDirection;
        player_state = PlayerState.CAMERA_TRANSITIONING;
        animator.speed = 0;
        x_speed = 0;
        y_speed = 0;
        OnScreenTransitioning?.Invoke(transition_direction, targetScreenPosition);
    }

    void FinishTransition()
    {
        player_state = PlayerState.FREE;
        //player.CanAcceptInput = true;
        animator.speed = 1f;
    }

    void FinishAction()
    {
        current_direction = action_direction;
        can_accept_input = true;
        right_key = false;
        up_key = false;
        left_key = false;
        down_key = false;
        player_state = PlayerState.FREE;
    }

}

