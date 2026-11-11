using UnityEngine;

public class SpeakBlock : MonoBehaviour
{
    public Player player;

    public string text_id { get; private set; }
    public bool can_interact { get; private set; }
    public bool player_in_range { get; private set; }

    

    void Start()
    {
        player = FindAnyObjectByType<Player>();
        player.OnInteractingWithSpeakBlock += HandlePlayerInteraction;
    }

    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // this returns and does nothing if the player is not the entity colliding
        if (!other.CompareTag("Player")) return;
        player_in_range = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        player_in_range = false;
    }

    void HandlePlayerInteraction()
    {
        Debug.Log("Now interacting with SpeakBlock!");
    }


}
