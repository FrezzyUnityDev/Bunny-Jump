using System;
using UnityEngine;
using UnityEngine.UI;

public class PrivacyPolicyView : BaseView
{
    [SerializeField] 
    private Button _backButton;

    public event Action OnBackClicked;

    private void OnEnable()
    {
        _backButton.onClick.AddListener(OnBackButtonClick);
    }

    private void OnDisable()
    {
        _backButton.onClick.RemoveListener(OnBackButtonClick);
    }

    private void OnBackButtonClick()
    {
        OnBackClicked?.Invoke();
    }
}
