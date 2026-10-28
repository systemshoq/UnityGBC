using UnityEngine;
using UnityEngine.EventSystems;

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

    private RectTransform touchArea;
    private Canvas canvas;
    private int activePointerId = int.MinValue;

    public Vector2 Direction { get; private set; }
    public bool IsHeld => activePointerId != int.MinValue;

    private void Awake()
    {
        touchArea = (RectTransform)transform;
        canvas = GetComponentInParent<Canvas>();

        // Make sure the ring + knob are centered on their own pivot
        baseRect.anchorMin = baseRect.anchorMax = baseRect.pivot = new Vector2(0.5f, 0.5f);
        handleRect.anchorMin = handleRect.anchorMax = handleRect.pivot = new Vector2(0.5f, 0.5f);

        SetVisible(!hideWhenIdle);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Only track the first finger; ignore additional touches
        if (IsHeld) return;
        activePointerId = eventData.pointerId;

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

        activePointerId = int.MinValue;
        Direction = Vector2.zero;
        handleRect.localPosition = baseRect.localPosition;
        SetVisible(!hideWhenIdle);
    }

    private bool ScreenToLocal(Vector2 screenPos, out Vector2 local)
    {
        Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(touchArea, screenPos, cam, out local);
    }

    private void SetVisible(bool visible)
    {
        baseRect.gameObject.SetActive(visible);
    }

    // Safety: if the object is disabled mid-touch, don't leave the player running
    private void OnDisable()
    {
        activePointerId = int.MinValue;
        Direction = Vector2.zero;
    }
}

