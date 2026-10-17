using System;
using UnityEngine;
using UnityEngine.UI;

public class StartGameUI : MonoBehaviour
{
    [SerializeField] private Button startGameButton;
    public static StartGameUI Instance { get; private set; }
    public event Action OnGameStart;

    private void Awake()
    {
        startGameButton.onClick.AddListener(HandleStartGameButtonClicked);
    }

    void HandleStartGameButtonClicked()
    {
        Debug.Log("Button Clicked!");
        OnGameStart?.Invoke();
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        startGameButton.onClick.RemoveListener(HandleStartGameButtonClicked);
    }
}
