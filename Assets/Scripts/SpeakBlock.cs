using System;
using UnityEngine;

public class SpeakBlock : MonoBehaviour
{
    public Player player;
    public TextBox textBox;

    [SerializeField] private GameObject canvas;

    public string text_id { get; private set; }
    public bool can_interact { get; private set; }
    public bool player_in_range { get; private set; }

    private TextBox current_textBox;

    [SerializeField] private GameObject textBox_prefab;

    public event Action OnTextBoxCreation;
    public event Action OnTextBoxDestruction;

    void Start()
    {
        player = FindAnyObjectByType<Player>();
        player.OnInteractingWithSpeakBlock += HandlePlayerInteraction;
        current_textBox = null;
        canvas = GameObject.FindWithTag("Canvas");
        textBox = FindAnyObjectByType<TextBox>();

        textBox.OnTextBoxDestroyed += HandleTextBoxDestruction;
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

    void HandlePlayerInteraction(SpeakBlock _currentSpeakBlock)
    {
        if (_currentSpeakBlock == this)
        {
            Debug.Log("Displaying current speak block text box!");
            // here the TextBox will be activated and the appropraite text will be loaded
            textBox.Show(text_id);
            OnTextBoxCreation?.Invoke();
        }
        
    }

    void HandleTextBoxDestruction()
    {
        player.OnInteractingWithSpeakBlock -= HandlePlayerInteraction;
        textBox.OnTextBoxDestroyed -= HandleTextBoxDestruction;
        OnTextBoxDestruction?.Invoke();
        
    }

}
