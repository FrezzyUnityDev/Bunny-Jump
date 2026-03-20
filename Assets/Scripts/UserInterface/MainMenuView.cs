using UnityEngine;
using UnityEngine.UI;
using System;

public class MainMenuView : MonoBehaviour
{
    [SerializeField]
    private Button _startButton;
    
    [SerializeField]
    private Button _recordsButton;
    
    [SerializeField]
    private Button _privacyButton;

    public event Action OnStartClicked;
    public event Action OnRecordsClicked;
    public event Action OnPrivacyClicked;

    private void OnEnable()
    {
        _startButton.onClick.AddListener(OnStartButtonClick);
        _recordsButton.onClick.AddListener(OnRecordsButtonClick);
        _privacyButton.onClick.AddListener(OnPrivacyButtonClick);
    }

    private void OnDisable()
    {
        _startButton.onClick.RemoveListener(OnStartButtonClick);
        _recordsButton.onClick.RemoveListener(OnRecordsButtonClick);
        _privacyButton.onClick.RemoveListener(OnPrivacyButtonClick);
    }

    private void OnStartButtonClick()
    {
        OnStartClicked?.Invoke();
    }

    private void OnRecordsButtonClick()
    {
        OnRecordsClicked?.Invoke();
    }

    private void OnPrivacyButtonClick()
    {
        OnPrivacyClicked?.Invoke();
    }
}