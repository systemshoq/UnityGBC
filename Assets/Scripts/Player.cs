using System;
using UnityEngine;
using UnityEngine.InputSystem;
using static Macros;

public class Player : MonoBehaviour
{
    public StartGameUI startGameUI;
    public PlayerControlsUI playerControlsUI;
    public Animator animator;
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public Camera camera;
    
    public enum PlayerState { FREE, CAMERA_TRANSITIONING }
    public event Action <int, float> OnScreenTransitioning;
    [SerializeField] private float movement_speed = 0;
    [SerializeField] private float x_speed = 0;
    [SerializeField] private float y_speed = 0;
    [SerializeField] private CameraManager camera_manager;

    public bool right_key { get; private set; }
    public bool up_key { get; private set; }
    public bool left_key { get; private set; }
    public bool down_key { get; private set; }

    public float worldMinX = 0f, worldMaxX = 40f;
    public float worldMinY = 0f, worldMaxY = 22.5f;

    int transition_direction;

    float screenTransitionTargetX, screenTransitionTargetY;
    bool canAcceptInput = true;

    PlayerState player_state;

    private int current_direction = DOWN;
    private int[] sprites = new int[4];

    static readonly int walk_right_hash = Animator.StringToHash("walking_right");
    static readonly int walk_up_hash = Animator.StringToHash("walking_up");
    static readonly int walk_left_hash = Animator.StringToHash("walking_left");
    static readonly int walk_down_hash = Animator.StringToHash("walking_down");

    public float uiHeight = 16f; // UI_HEIGHT in world units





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

    void Update()
    {
        switch (player_state)
        {
            case PlayerState.FREE:
                UpdateWhileFree();
                break;
            case PlayerState.CAMERA_TRANSITIONING:
                UpdateWhileCameraTransitioning();
                break;
            default:
                break;
        }

    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(x_speed, y_speed);
    }

    void UpdateWhileFree()
    {
        var keyboard = Keyboard.current;

        CheckForMovementKeyPresses(keyboard);
        SetPlayerMovementSpeedInEachDirection();
        SetPlayerDirectionSprite();

        CheckScreenTransitionTrigger();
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

    void CheckForMovementKeyPresses(Keyboard keyboard)
    {
        right_key = keyboard.dKey.isPressed || playerControlsUI.rightArrowButtonClicked;
        up_key = keyboard.wKey.isPressed || playerControlsUI.upArrowButtonClicked;
        left_key = keyboard.aKey.isPressed || playerControlsUI.leftArrowButtonClicked;
        down_key = keyboard.sKey.isPressed || playerControlsUI.downArrowButtonClicked;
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
            animator.speed = 1;
        }
        animator.Play(sprites[current_direction]);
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
            Debug.Log("Going RIGHT");
            screenTransitionTargetX = viewRight + viewW - (camera.orthographicSize * camera.aspect);
            BeginTransition(RIGHT, screenTransitionTargetX);
        }
        else if (left_key
                 && x - spriteW / 3f < viewLeft
                 && Mathf.Abs(viewLeft - worldMinX) > eps)
        {
            Debug.Log("Going LEFT");
            screenTransitionTargetX = viewLeft - viewW + (camera.orthographicSize * camera.aspect);
            BeginTransition(LEFT, screenTransitionTargetX);
        }
        else if (down_key
                 && y <= viewBottom
                 && Mathf.Abs(viewBottom - worldMinY) > eps)
        {
            Debug.Log("Going DOWN");
            screenTransitionTargetY = viewBottom - viewH - (0.5f * uiHeight) + (camera.orthographicSize * camera.aspect);
            BeginTransition(DOWN, screenTransitionTargetY);
        }
        else if (up_key
                 && y + spriteH / 2f > viewTop
                 && Mathf.Abs(viewTop - worldMaxY) > eps)
        {
            Debug.Log("Going UPPPPP");
            screenTransitionTargetY = viewTop + viewH + (0.5f * uiHeight) - (camera.orthographicSize * camera.aspect);
            Debug.Log($"THIS THIS THIS screenTransitionTargetY: {screenTransitionTargetY}");
            BeginTransition(UP, screenTransitionTargetY);
        }
    }

    void BeginTransition(int transitionDirection, float targetScreenPosition)
    {
        Debug.Log($"transitionDirection value: {transitionDirection}");
        transition_direction = transitionDirection;
        player_state = PlayerState.CAMERA_TRANSITIONING;
        animator.speed = 0;
        OnScreenTransitioning?.Invoke(transition_direction, targetScreenPosition);
        Debug.Log($"player_state is now: {player_state}");
    }

    void FinishTransition()
    {
        player_state = PlayerState.FREE;
        //player.CanAcceptInput = true;
        animator.speed = 1f;
        Debug.Log($"player_state is now: {player_state}");
    }


}
