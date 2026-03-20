using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverView : BaseView
{
    [SerializeField] 
    private Button _playAgainButton;
    
    [SerializeField] 
    private Button _backButton;
    
    [SerializeField] 
    private TMP_Text _scoreText;

    public event Action OnPlayAgainClicked;
    public event Action OnBackClicked;

    private void OnEnable()
    {
        _playAgainButton.onClick.AddListener(OnPlayAgainButtonClick);
        _backButton.onClick.AddListener(OnBackButtonClick);
    }

    private void OnDisable()
    {
        _playAgainButton.onClick.RemoveListener(OnPlayAgainButtonClick);
        _backButton.onClick.RemoveListener(OnBackButtonClick);
    }

    private void OnPlayAgainButtonClick()
    {
        OnPlayAgainClicked?.Invoke();
    }

    private void OnBackButtonClick()
    {
        OnBackClicked?.Invoke();
    }

    public void Show(int score)
    {
        base.Show();
        _scoreText.text = $"Score: {score}";
    }
}