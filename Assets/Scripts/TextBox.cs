using System;
using System.Drawing;
using Unity.VisualScripting;
//using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class TextBox : MonoBehaviour
{
    /*
    
    public StartGameUI startGameUI;
    
    public PlayerControlsUI playerControlsUI;
    //public Animator animator;
    public SpriteRenderer sr;
    
    public Keyboard keyboard;
    

    

    public Image image;

    public void Show() { image.enabled = true; }
    public void Hide() { image.enabled = false; }

    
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
    public Camera camera;
    public Player player;
    public InGameUI inGameUI;
    public TMP_Text textMesh;

    private RectTransform rt;

    private float viewH;
    private float viewW;
    private float viewLeft;
    private float viewRight;
    private float viewTop;
    private float viewBottom;
    private string text_id;
    public float uiHeight;

    int page;
    int page_number;
    float text_speed;
    float delay;
    float text_length;
    float current_visible_chars_count;
    string[] text = new string[10];
    //int[] text_length = new int[10];
    bool reached_end_of_page;
    bool current_page_setup;
    bool hidden;
    bool typing;
    
    public SpeakBlock associated_speakBlock;

    public event Action OnTextBoxDestroyed;

    [SerializeField] private Button textBox_image_button;
    public Image image;
    public Button button;

    


    void Awake()
    {
        /*
        

        sr = GetComponent<SpriteRenderer>();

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
        camera = Camera.main;
        player = FindAnyObjectByType<Player>();
        uiHeight = 16f; // UI_HEIGHT in world units
        rt = GetComponent<RectTransform>();
        textMesh = GetComponentInChildren<TMP_Text>();

        viewH = camera.orthographicSize * 2f;
        viewW = viewH * camera.aspect;
        viewLeft = camera.transform.position.x - viewW / 2f;
        viewRight = camera.transform.position.x + viewW / 2f;
        viewTop = camera.transform.position.y + viewH / 2f;
        viewBottom = camera.transform.position.y - viewH / 2f;

        page = 0;
        page_number = 0;
        current_visible_chars_count = 0f;
        //text_length[0] = text[0]?.Length ?? 0; 
        text_speed = 30f;
        delay = 1f / text_speed;
        current_page_setup = false;
        typing = false;

        image = GetComponent<Image>();
        button = GetComponent<Button>();

        text_id = "";

        Hide();
    }

    private void Start()
    {
        textBox_image_button.onClick.AddListener(HandleTextBoxInteraction);
    }

    void Update()
    {
        if (!hidden)
        {
            if (!current_page_setup)
            {
                textMesh.text = text[page];
                textMesh.maxVisibleCharacters = 0;
                current_visible_chars_count = 0;
                text_length = text[page].Length;
                typing = true;
                current_page_setup = true;
            }
            if (typing)
            {
                current_visible_chars_count += text_speed * Time.deltaTime;
                textMesh.maxVisibleCharacters = (int)current_visible_chars_count;

                if (textMesh.maxVisibleCharacters >= text_length)
                {
                    typing = false;
                }
            }
        }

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
        */
        
        
    }

    public void Show(String _textID)
    {
        textMesh.enabled = true;
        text_id = _textID;

        // set height of TextBox based on player's y-location on screen
        float player_y = player.transform.position.y;
        if (player_y >= viewTop - (viewH / 2))
        {
            rt.anchoredPosition = new Vector2(0f, -42f);
        }
        else
        {
            rt.anchoredPosition = new Vector2(0f, 24f);
        }

        LoadGameText();
        hidden = false;
        image.enabled = true;
        button.interactable = true;
    }

    public void Hide()
    {
        hidden = true;
        image.enabled = false;
        button.interactable = false;
        textMesh.enabled = false;
        current_page_setup = false;
        text_id = "Test";
        OnTextBoxDestroyed?.Invoke();
    }

    void HandleTextBoxInteraction()
    {
        if (page < page_number - 1)
        {
            page++;
            current_page_setup = false;
        } else
        {
            page = 0;
            page_number = 0;
            Array.Clear(text, 0, text.Length);
            Hide();
        }
        
    }

    void LoadGameText()
    {
        string[] lines = GameText.Get(text_id);
        foreach (string line in lines)
        {
            AddTextToPages(line);
        }
    }

    void AddTextToPages(string _line)
    {
        text[page_number] = _line;
        page_number++;
    }
}
