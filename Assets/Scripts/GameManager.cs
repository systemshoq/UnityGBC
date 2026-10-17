using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public StartGameUI startGameUI;
    bool gameStarted = false;

    

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.Log("More than one GameManager Instance detected!");
        }
        Instance = this;
    }

    private void Start()
    {
        startGameUI = FindAnyObjectByType<StartGameUI>();
        startGameUI.OnGameStart += StartGame;
    }

    void StartGame()
    {
        gameStarted = true;
        Debug.Log("Game Started!");
        startGameUI.OnGameStart -= StartGame;
    }
}
