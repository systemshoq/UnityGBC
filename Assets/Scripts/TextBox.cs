using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class TextBox : MonoBehaviour
{
    /*
    public Player player;
    public StartGameUI startGameUI;
    public InGameUI inGameUI;
    public PlayerControlsUI playerControlsUI;
    //public Animator animator;
    public SpriteRenderer sr;
    public Camera camera;
    public Keyboard keyboard;
    

    

    public Image image;

    public void Show() { image.enabled = true; }
    public void Hide() { image.enabled = false; }

    private float viewH;
    private float viewW;
    private float viewLeft;
    private float viewRight;
    private float viewTop;
    private float viewBottom;
    public float uiHeight;
    int[] textBox_sprites;
    float textBox_x;
    float textBox_y;
    float spriteW;
    float spriteH;
    float textBox_width;
    float textBox_height;
    float textBox_image;
    float text_border;
    float line_separation;
    float line_width;

    int page;
    int page_number;
    string[] text = new string[10];
    int[] text_length = new int[10];
    float[] text_offset_x;
    float text_speed;
    float draw_char;
    bool can_skip_text;

    string[] dialogue_option = new string[10];
    int[] dialogue_option_link_id = new int[10];
    int dialogue_option_position;
    int dialogue_option_number;
    bool reached_end_of_page;
    bool displaying_options;
    bool has_been_setup;
    */
    bool interaction = false;
    
    public SpeakBlock associated_speakBlock;

    public event Action OnTextBoxDestroyed;

    [SerializeField] private Button textBox_image_button;
    public Image image;
    public Button button;

    public void Show() { image.enabled = true; button.interactable = true; }
    public void Hide() { image.enabled = false; button.interactable = false; }


    void Awake()
    {
        /*
        camera = Camera.main;

        sr = GetComponent<SpriteRenderer>();
        

        player = FindAnyObjectByType<Player>();
        uiHeight = 16f; // UI_HEIGHT in world units



        viewH = camera.orthographicSize * 2f;
        viewW = viewH * camera.aspect;
        viewLeft = camera.transform.position.x - viewW / 2f;
        viewRight = camera.transform.position.x + viewW / 2f;
        viewTop = camera.transform.position.y + viewH / 2f;
        viewBottom = camera.transform.position.y - viewH / 2f;

        textBox_x = viewLeft;
        textBox_y = viewTop - 96;
        textBox_width = viewW - 32;
        textBox_height = 42;
        textBox_image = 0;
        text_border = 8;
        line_separation = 12;
        line_width = textBox_width - (text_border * 2);

        sr.size = new Vector2(textBox_width, textBox_height);
        spriteW = sr.bounds.size.x;
        spriteH = sr.bounds.size.y;

        page = 0;
        page_number = 0;
        text[0] = "Test text!!!!";
        text_length[0] = text[0]?.Length ?? 0; // account for null or empty value
        text_speed = 1;
        draw_char = 0;
        can_skip_text = false;
        associated_speakBlock = null;

        dialogue_option[0] = "";
        dialogue_option_link_id[0] = -1;
        dialogue_option_position = 0;
        dialogue_option_number = 0;
        reached_end_of_page = false;
        displaying_options = false;
        has_been_setup = false;
        */


        image = GetComponent<Image>();
        button = GetComponent<Button>();
        Hide();
    }

    private void Start()
    {
        textBox_image_button.onClick.AddListener(HandleTextBoxInteraction);

        
    }

    void Update()
    {
        /*
        if (!has_been_setup)
        {
            has_been_setup = true;

            // loop throught the pages
            for (int p = 0; p < page_number; p++)
            {
                // get number of characters on each page
                text_length[p] = text[p]?.Length ?? 0;
                text_offset_x[p] = 16;
            }

        }

        // displaying the text, character by character
        if (draw_char < text_length[page] && !reached_end_of_page)
        {
            draw_char += text_speed;
            draw_char = Mathf.Clamp(draw_char, 0, text_length[page]);
        } else
        {
            reached_end_of_page = true;
        }

        // flip through the pages
        if (interaction)
        {
            // if the text is finished displaying
            if (draw_char == text_length[page])
            {
                // next page
                if (page < page_number - 1)
                {
                    page++;
                    draw_char = 0;
                    reached_end_of_page = false;
                }
                else // destroy textBox
                {
                    // link text for options
                    if (dialogue_option_number > 0)
                    {

                    }
                    else
                    {
                        OnTextBoxDestroyed?.Invoke();
                        Destroy(gameObject);
                    }

                }
            }
            // if the text is not finished displaying
            else
            {
                draw_char = text_length[page];
            }
        }

        // set height of TextBox based on player's y-location on screen
        float player_y = player.transform.position.y;
        if (player_y >= viewTop - uiHeight - (viewH / 2))
        {

        } else
        {

        }
        */
        

        if (interaction)
        {
            Debug.Log("SUPPOSED TO CLOSE!!!!!");
            Hide();
        }
    }

    void HandleTextBoxInteraction()
    {
        interaction = true;
    }

}
