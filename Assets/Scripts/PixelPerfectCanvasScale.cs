using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasScaler))]
public class PixelPerfectCanvasScale : MonoBehaviour
{
    public int refWidth = 256;
    public int refHeight = 144;
    public bool stretchFill = false;   // match the Pixel Perfect Camera's Stretch Fill

    CanvasScaler scaler;
    int lastW, lastH;

    void Awake() => scaler = GetComponent<CanvasScaler>();

    void Update()
    {
        if (Screen.width == lastW && Screen.height == lastH) return;
        lastW = Screen.width;
        lastH = Screen.height;

        float zoom = Mathf.Min(Screen.width / (float)refWidth,
                               Screen.height / (float)refHeight);

        if (!stretchFill)
            zoom = Mathf.Max(1, Mathf.Floor(zoom));   // same integer zoom as the camera

        scaler.scaleFactor = zoom;
    }
}