using System;
using UnityEngine;
using UnityEngine.UI;

public class StartGameUI : MonoBehaviour
{
    [SerializeField] private Button startGameButton;
    public static StartGameUI Instance { get; private set; }
    public event Action OnGameStart;

    private Player player;
    private PlayerControlsUI playerControlsUI;

    private void Awake()
    {
        player = FindAnyObjectByType<Player>();
        playerControlsUI = FindAnyObjectByType<PlayerControlsUI>();
        startGameButton.onClick.AddListener(HandleStartGameButtonClicked);
    }

    void HandleStartGameButtonClicked()
    {
        Debug.Log("Button Clicked!");
        player.SetPlayerState(Player.PlayerState.FREE);
        OnGameStart?.Invoke();
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        startGameButton.onClick.RemoveListener(HandleStartGameButtonClicked);
    }
}
