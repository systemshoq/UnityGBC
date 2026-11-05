using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerControlsUI : MonoBehaviour
{
    [SerializeField] private Button rightArrowButton;
    [SerializeField] private Button upArrowButton;
    [SerializeField] private Button leftArrowButton;
    [SerializeField] private Button downArrowButton;

    [SerializeField] private Button rightActionButton;
    [SerializeField] private Button leftActionButton;

    public bool rightArrowButtonClicked;
    public bool upArrowButtonClicked;
    public bool leftArrowButtonClicked;
    public bool downArrowButtonClicked;

    public bool rightActionButtonClicked;
    public bool leftActionButtonClicked;

    public static PlayerControlsUI Instance { get; private set; }

    public event Action OnPlayerFreeControl;

    void Start()
    {
    }

    private void Update()
    {
        rightArrowButtonClicked = rightArrowButton.IsPressed();
        upArrowButtonClicked = upArrowButton.IsPressed();
        leftArrowButtonClicked = leftArrowButton.IsPressed();
        downArrowButtonClicked = downArrowButton.IsPressed();

        rightActionButtonClicked = rightActionButton.IsPressed();
        leftActionButtonClicked = leftActionButton.IsPressed();
    }
}
