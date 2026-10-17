using System;
using UnityEngine;
using static Macros;
using static Player;
using static UnityEditor.PlayerSettings;

public class CameraManager : MonoBehaviour
{
    Camera camera;
    [SerializeField] public Player player;
    SpriteRenderer player_sprite;

    public event Action OnFinishTransition;

    public enum CameraState { STATIONARY, TRANSITIONING }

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
    }

    void OnDisable()
    {
        player.OnScreenTransitioning -= SetCameraStateToTransitioning;
    }

    void Update()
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
    }

    void UpdateWhileStationary()
    {
        
    }

    void UpdateWhileTransitioning()
    {
        switch (camera_transition_direction)
        {
            case RIGHT:
                Vector3 pos_right = camera.transform.position;
                if (pos_right.x < target_camera_position)
                {
                    pos_right.x = Mathf.MoveTowards(pos_right.x, target_camera_position, 3f * Time.fixedDeltaTime);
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
                    pos_up.y = Mathf.MoveTowards(pos_up.y, target_camera_position, 3f * Time.fixedDeltaTime);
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
                    pos_left.x = Mathf.MoveTowards(pos_left.x, target_camera_position, 3f * Time.fixedDeltaTime);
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
                    pos_down.y = Mathf.MoveTowards(pos_down.y, target_camera_position, 3f * Time.fixedDeltaTime);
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
}
