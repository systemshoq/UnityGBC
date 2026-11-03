using System;
using UnityEngine;
using static Macros;
using static Player;

public class CameraManager : MonoBehaviour
{
    Camera camera;
    private Camera barsCamera;
    private int lastWidth, lastHeight;
    [SerializeField] public Player player;
    SpriteRenderer player_sprite;

    public event Action OnFinishTransition;

    public enum CameraState { STATIONARY, TRANSITIONING }

    [SerializeField] private float tilesWide = 16f;
    [SerializeField] private float tilesTall = 9f;
    [SerializeField] private float tileSize = 1f;
    [SerializeField] private Color barColor = Color.black;


    public struct Last_camera_position_info 
    {
        public float x;
        public float y;
        public float width;
        public float height;
        public string previous_room;   
    }

    CameraState camera_state;
    float target_camera_position;
    int camera_transition_direction;
    int camera_transition_speed = 4;


    void Start()
    {
        camera_state = CameraState.STATIONARY;
        camera = Camera.main;
        player.OnScreenTransitioning += SetCameraStateToTransitioning;
        //EnsureBarsCamera();
        //Apply();
    }

    void OnDisable()
    {
        player.OnScreenTransitioning -= SetCameraStateToTransitioning;
    }

    void FixedUpdate()
    {
        switch (camera_state)
        {
            case CameraState.STATIONARY:
                UpdateWhileStationary();
                break;
            case CameraState.TRANSITIONING:
                UpdateWhileTransitioning();
                break;
            default:
                break;
        }

       //if (Screen.width != lastWidth || Screen.height != lastHeight)
        //    Apply();

    }

    void UpdateWhileStationary()
    {
        
    }

    void UpdateWhileTransitioning()
    {
        float deltaTime = Time.fixedDeltaTime;
        switch (camera_transition_direction)
        {
            case RIGHT:
                Vector3 pos_right = camera.transform.position;
                if (pos_right.x < target_camera_position)
                {
                    pos_right.x = Mathf.MoveTowards(pos_right.x, target_camera_position, 10f * deltaTime);
                    camera.transform.position = pos_right;
                }
                else
                {
                    FinishCameraTransition();
                }
                break;

            case UP:
                Vector3 pos_up = camera.transform.position;
                if (pos_up.y < target_camera_position)
                {
                    pos_up.y = Mathf.MoveTowards(pos_up.y, target_camera_position, 10f * deltaTime);
                    camera.transform.position = pos_up;
                }
                else
                {
                    FinishCameraTransition();
                }
                break;

            case LEFT:
                Vector3 pos_left = camera.transform.position;
                if (pos_left.x > target_camera_position)
                {
                    pos_left.x = Mathf.MoveTowards(pos_left.x, target_camera_position, 10f * deltaTime);
                    camera.transform.position = pos_left;
                }
                else
                {
                    FinishCameraTransition();
                }
                break;

            case DOWN:
                Vector3 pos_down = camera.transform.position;
                if (pos_down.y > target_camera_position)
                {
                    pos_down.y = Mathf.MoveTowards(pos_down.y, target_camera_position, 10f * deltaTime);
                    camera.transform.position = pos_down;
                }
                else
                {
                    FinishCameraTransition();
                }
                break;

            default:
                break;
        }
    }

    void SetCameraStateToTransitioning(int cameraTransitionDirection, float targetCameraTransition)
    {
        camera_state = CameraState.TRANSITIONING;
        camera_transition_direction = cameraTransitionDirection;
        //float halfWidth = camera.orthographicSize * camera.aspect;
        target_camera_position = targetCameraTransition;
        Debug.Log($"target_camera_position value: {target_camera_position}");
    }

    void FinishCameraTransition()
    {
        camera_state = CameraState.STATIONARY;
        OnFinishTransition?.Invoke();
    }

    private void Apply()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;

        // Orthographic size is HALF the visible height in world units
        camera.orthographicSize = tilesTall * tileSize * 0.5f;

        float targetAspect = tilesWide / tilesTall;
        float screenAspect = (float)Screen.width / Screen.height;

        Rect r = new Rect(0f, 0f, 1f, 1f);

        if (screenAspect > targetAspect)
        {
            // Screen is wider than 16:9 -> pillarbox (bars left/right)
            float width = targetAspect / screenAspect;
            r.width = width;
            r.x = (1f - width) * 0.5f;
        }
        else if (screenAspect < targetAspect)
        {
            // Screen is taller than 16:9 -> letterbox (bars top/bottom)
            float height = screenAspect / targetAspect;
            r.height = height;
            r.y = (1f - height) * 0.5f;
        }

        camera.rect = r;
    }

    // A second camera that only clears the whole screen to black, so the bars
    // never show stale frames or garbage on real devices.
    private void EnsureBarsCamera()
    {
        if (!Application.isPlaying) return;

        const string barsName = "BarsCamera";
        Transform existing = transform.Find(barsName);
        GameObject go = existing != null ? existing.gameObject : new GameObject(barsName);
        go.transform.SetParent(transform, false);

        barsCamera = go.GetComponent<Camera>();
        if (barsCamera == null) barsCamera = go.AddComponent<Camera>();

        barsCamera.clearFlags = CameraClearFlags.SolidColor;
        barsCamera.backgroundColor = barColor;
        barsCamera.cullingMask = 0;          // renders nothing, just clears
        barsCamera.depth = camera.depth - 1;    // draws before the main camera
        barsCamera.rect = new Rect(0, 0, 1, 1);

        // Prevent a duplicate AudioListener if the main camera has one
        var listener = go.GetComponent<AudioListener>();
        if (listener != null) Destroy(listener);
    }

}
