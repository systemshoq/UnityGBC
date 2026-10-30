using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class FloatingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Visuals")]
    [SerializeField] private RectTransform baseRect;
    [SerializeField] private RectTransform handleRect;

    [Header("Behaviour")]
    [SerializeField, Range(0f, 0.5f)] private float deadZone = 0.1f;
    [Tooltip("If the finger drags past the ring, the ring slides along with it (like Roblox).")]
    [SerializeField] private bool followFinger = true;
    [Tooltip("Hide the joystick visuals when not touching.")]
    [SerializeField] private bool hideWhenIdle = true;

    [Header("Debug")]
    [Tooltip("Logs why the joystick was released (pointer up, watchdog, disabled, focus lost...).")]
    [SerializeField] private bool logReleases = false;

    private const int NoPointer = int.MinValue;

    private RectTransform touchArea;
    private Canvas canvas;
    private int activePointerId = NoPointer;

    // Touch tracking (new Input System)
    private bool trackingTouch;
    private int trackedTouchId;

    public Vector2 Direction { get; private set; }
    public bool IsHeld => activePointerId != NoPointer;

    private bool is_active = true;

    public Player player;

    private void Awake()
    {
        touchArea = (RectTransform)transform;
        canvas = GetComponentInParent<Canvas>();

        player = FindAnyObjectByType<Player>();

        // Make sure the ring + knob are centered on their own pivot
        baseRect.anchorMin = baseRect.anchorMax = baseRect.pivot = new Vector2(0.5f, 0.5f);
        handleRect.anchorMin = handleRect.anchorMax = handleRect.pivot = new Vector2(0.5f, 0.5f);

        SetVisible(!hideWhenIdle);
    }

    private void Update()
    {
        /*
        if (is_active && player.player_state == Player.PlayerState.INVENTORY)
        {
            gameObject.SetActive(false);
            is_active = false;
        }
        if (!is_active && player.player_state == Player.PlayerState.FREE)
        {
            gameObject.SetActive(true);
            is_active = true;
        }
        */

        // Watchdog: UI events can be dropped (touch cancelled, system gesture, canvas toggled
        // mid-touch...). If the tracked finger is gone, release no matter what the events said.
        if (IsHeld && !IsTrackedPointerStillDown())
            ReleaseJoystick("watchdog: tracked pointer no longer down");
    }

    // ---------------------------------------------------------------
    // Pointer events
    // ---------------------------------------------------------------

    public void OnPointerDown(PointerEventData eventData)
    {
        if (IsHeld)
        {
            // A second finger while the first is genuinely still down -> ignore it.
            if (IsTrackedPointerStillDown()) return;

            // Otherwise the previous release was lost; recover instead of staying locked.
            ReleaseJoystick("recovered stale lock on new press");
        }

        activePointerId = eventData.pointerId;

        // Remember exactly which touch we're following so the watchdog can verify it.
        trackingTouch = false;
        if (eventData is ExtendedPointerEventData ext && ext.pointerType == UIPointerType.Touch)
        {
            trackingTouch = true;
            trackedTouchId = ext.touchId;
        }

        if (ScreenToLocal(eventData.position, out Vector2 local))
            baseRect.localPosition = local;      // joystick appears under the finger

        handleRect.localPosition = baseRect.localPosition;
        SetVisible(true);
        Direction = Vector2.zero;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;
        if (!ScreenToLocal(eventData.position, out Vector2 fingerLocal)) return;

        float radius = baseRect.sizeDelta.x * 0.5f;
        Vector2 center = baseRect.localPosition;
        Vector2 offset = fingerLocal - center;

        // Optionally drag the ring along when the finger leaves it
        if (followFinger && offset.magnitude > radius)
        {
            Vector2 overshoot = offset.normalized * (offset.magnitude - radius);
            center += overshoot;
            baseRect.localPosition = center;
            offset = fingerLocal - center;
        }

        Vector2 clamped = Vector2.ClampMagnitude(offset, radius);
        Vector2 normalized = clamped / radius;

        Direction = normalized.magnitude < deadZone ? Vector2.zero : normalized;
        handleRect.localPosition = center + clamped;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;
        ReleaseJoystick("pointer up");
    }

    // ---------------------------------------------------------------
    // Release / safety nets
    // ---------------------------------------------------------------

    // Single reset path used by every release scenario
    private void ReleaseJoystick(string reason)
    {
        if (logReleases && IsHeld)
            Debug.Log($"[FloatingJoystick] released: {reason}");

        activePointerId = NoPointer;
        trackingTouch = false;
        Direction = Vector2.zero;

        if (baseRect != null && handleRect != null)
        {
            handleRect.localPosition = baseRect.localPosition;
            SetVisible(!hideWhenIdle);
        }
    }

    private bool IsTrackedPointerStillDown()
    {
        if (trackingTouch)
        {
            Touchscreen ts = Touchscreen.current;
            if (ts == null) return false;

            // Exact check: is the specific touch we started with still in progress?
            foreach (var touch in ts.touches)
            {
                if (touch.isInProgress && touch.touchId.ReadValue() == trackedTouchId)
                    return true;
            }
            return false;
        }

        // Mouse / pen / legacy input module: can't match an exact finger, so just
        // check that some pointer is still pressed.
        return AnyPointerDown();
    }

    private static bool AnyPointerDown()
    {
        Mouse mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.isPressed) return true;

        Pen pen = Pen.current;
        if (pen != null && pen.tip.isPressed) return true;

        Touchscreen ts = Touchscreen.current;
        if (ts != null)
        {
            foreach (var touch in ts.touches)
                if (touch.isInProgress) return true;
        }

        return false;
    }

    // If the object is disabled mid-touch, don't leave the player running
    // (and don't leave the ring stuck on screen)
    private void OnDisable()
    {
        ReleaseJoystick("OnDisable");
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus) ReleaseJoystick("application lost focus");
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) ReleaseJoystick("application paused");
    }

    // ---------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------

    private bool ScreenToLocal(Vector2 screenPos, out Vector2 local)
    {
        Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(touchArea, screenPos, cam, out local);
    }

    private void SetVisible(bool visible)
    {
        baseRect.gameObject.SetActive(visible);
    }
}