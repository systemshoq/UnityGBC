using System;
using System.Reflection.Metadata;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;
using static Macros;
using static UnityEditor.Progress;

public class Player : MonoBehaviour
{
    public StartGameUI startGameUI;
    public PlayerControlsUI playerControlsUI;
    public Animator animator;
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public Camera camera;
    
    public enum PlayerState { FREE, CAMERA_TRANSITIONING, ACTION_KEY_PRESSED }
    [SerializeField] private float movement_speed = 0;
    [SerializeField] private float x_speed = 0;
    [SerializeField] private float y_speed = 0;
    [SerializeField] private CameraManager camera_manager;
    [SerializeField] private FloatingJoystick joystick;
    [SerializeField] private bool rotateToMovement = false;

    public event Action<int, float> OnScreenTransitioning;
    public event Action OnItemCollision;

    public bool right_key { get; private set; }
    public bool up_key { get; private set; }
    public bool left_key { get; private set; }
    public bool down_key { get; private set; }

    private Vector2 joystick_input;

    public bool right_action { get; private set; }
    public bool left_action { get; private set; }

    private int right_equipment{ get; set; }
    private int left_equipment { get; set; }

    public float worldMinX = 0f, worldMaxX = 40f;
    public float worldMinY = 0f, worldMaxY = 22.5f;

    PlayerState player_state;

    private int transition_direction;
    private float screenTransitionTargetX, screenTransitionTargetY;

    private float action_key_cooldown_duration = 0.5f;
    private float action_key_cooldown_timer = 0f;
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

    private Item[,] inventory_collectibles = new Item[3,5];
    private int inventory_collectibles_count = 0;

    private Item[,] inventory_equipment = new Item[3,5];
    private int inventory_equipment_count = 0;


    void Start()
    {
        camera = Camera.main;
        camera_manager.OnFinishTransition += FinishTransition;

        animator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();

        startGameUI = FindAnyObjectByType<StartGameUI>();
        startGameUI.OnGameStart += EnablePhysics;

        playerControlsUI = FindAnyObjectByType<PlayerControlsUI>();

        player_state = PlayerState.FREE;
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
    }

    void EnablePhysics()
    {
        startGameUI.OnGameStart -= EnablePhysics;
        Debug.Log("Physics now in motion!");
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
       // do something when player collides with object, per object's Tag
    }


    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(x_speed, y_speed);
        rb.linearVelocity = joystick_input * movement_speed;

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
            default:
                break;
        }

        // Count down the timer
        if (action_key_cooldown_timer > 0f)
        {
            Debug.Log($"Cool down timer on action presses: {action_key_cooldown_timer}");
            action_key_cooldown_timer -= Time.deltaTime;
        }
    }

    void UpdateWhileFree()
    {
        var keyboard = Keyboard.current;
        SetPlayerMovementSpeedInEachDirection();
        SetPlayerDirectionSprite();
        CheckScreenTransitionTrigger();
        CheckForInput(keyboard);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Item item))
        {
            OnItemCollision?.Invoke();
            HandleItemCollision(item);
        }
    }

    void HandleItemCollision(Item item)
    {
        switch (item.item_type)
        {
            case Item.ItemType.COLLECTIBLE:
                //inventory_collectibles[inventory_collectibles_count] = item;
                inventory_collectibles_count++;

                bool _itemPlacedInInventory = false;
                for (int i = 0; i < inventory_collectibles.GetLength(0); i++)
                {
                    for (int j = 0; j < inventory_collectibles.GetLength(1); j++)
                    {
                        if (inventory_collectibles[i, j] == null && _itemPlacedInInventory == false) 
                        {
                            inventory_collectibles[i, j] = item;
                            inventory_collectibles[i, j].currentMenuLevel = i;
                            inventory_collectibles[i, j].currentMenuPosition = j;
                            _itemPlacedInInventory = true;
                        }
                    }
                }
                break;
            default:
                break;
        }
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

    void UpdateWhileAction()
    {
        
    }

    void CheckForInput(Keyboard keyboard)
    {
        if (can_accept_input == true)
        {
            joystick_input = Vector2.zero;

            // 1) On-screen joystick
            if (joystick != null)
                joystick_input = joystick.Direction;

            // 2) Gamepad left stick
            if (joystick_input == Vector2.zero && Gamepad.current != null)
                joystick_input = Gamepad.current.leftStick.ReadValue();



            right_key = keyboard.dKey.isPressed || playerControlsUI.rightArrowButtonClicked;
            up_key = keyboard.wKey.isPressed || playerControlsUI.upArrowButtonClicked;
            left_key = keyboard.aKey.isPressed || playerControlsUI.leftArrowButtonClicked;
            down_key = keyboard.sKey.isPressed || playerControlsUI.downArrowButtonClicked;
            //joystick = 
        }
            if (action_key_cooldown_timer <= 0f )
            {

                right_action = keyboard.lKey.isPressed || playerControlsUI.rightActionButtonClicked;
                left_action = keyboard.kKey.isPressed || playerControlsUI.leftActionButtonClicked;

                if (right_action || left_action)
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
        }
        if (x_speed == 0) {
            if (y_speed > 0) { current_direction = UP; }
            if (y_speed < 0) { current_direction = DOWN; }
            /*
            if (isCollidingHoriz and (face == DOWN or face == UP))
            {
                if (left_key) { face = LEFT; }
                else if (right_key) { face = RIGHT; }
            }*/
        }
        if (x_speed == 0 && y_speed == 0)
        {
            animator.speed = 0;
        } else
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
        Vector2 dir = new Vector2(x, y);
        if (dir.sqrMagnitude > 1f) dir.Normalize();
        x_speed = dir.x * movement_speed;
        y_speed = dir.y * movement_speed;// diagonally
        if ((right_key && up_key) || (right_key && down_key) || (left_key && up_key) || (left_key && down_key)) {
            x_speed = ((right_key ? 1 : 0) - (left_key ? 1 : 0)) * movement_speed * 0.65f;
            y_speed = ((up_key ? 1 : 0) - (down_key ? 1 : 0)) * movement_speed * 0.65f;
        // straight left, right, up, or down
        } else
        {
            x_speed = ((right_key ? 1 : 0) - (left_key ? 1 : 0)) * movement_speed;
            y_speed = ((up_key ? 1 : 0) - (down_key ? 1 : 0)) * movement_speed;
        }
        joystick_input = Vector2.ClampMagnitude(new Vector2(x_speed, y_speed), 1f);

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
            screenTransitionTargetY = viewBottom - camera.orthographicSize;
            BeginTransition(DOWN, screenTransitionTargetY);
        }
        else if (up_key
                 && y + spriteH / 2f > viewTop
                 && Mathf.Abs(viewTop - worldMaxY) > eps)
        {
            screenTransitionTargetY = viewTop + camera.orthographicSize;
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
