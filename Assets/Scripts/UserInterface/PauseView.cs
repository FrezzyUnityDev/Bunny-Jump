using System;
using UnityEngine;
using UnityEngine.UI;

public class PauseView : BaseView
{
    [SerializeField] 
    private Button _resumeButton;
    
    [SerializeField] 
    private Button _exitButton;

    public event Action OnResumeClicked;
    public event Action OnExitClicked;

    private void OnEnable()
    {
        _resumeButton.onClick.AddListener(OnResumeButtonClick);
        _exitButton.onClick.AddListener(OnExitButtonClick);
    }

    private void OnDisable()
    {
        _resumeButton.onClick.RemoveListener(OnResumeButtonClick);
        _exitButton.onClick.RemoveListener(OnExitButtonClick);
    }

    private void OnResumeButtonClick()
    {
        OnResumeClicked?.Invoke();
    }

    private void OnExitButtonClick()
    {
        OnExitClicked?.Invoke();
    }
}