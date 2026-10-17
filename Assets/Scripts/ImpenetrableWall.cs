using UnityEngine;

public class ImpenetrableWall : MonoBehaviour
{
    void Start()
    {
        GetComponent<SpriteRenderer>().enabled = false;
    }

}
